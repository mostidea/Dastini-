using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shift_System.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(int, string)> Registeration(RegistrationModel model);
        Task<(int, string)> Login(LoginModel model);
        Task<(int, UserInfoModel)> GetUserInfo(string userId);
        Task<(int, string)> ChangePassword(string userId, string currentPassword, string newPassword);
        Task<(int, string)> UpdateUser(string userId, UpdateUserModel model);
        Task<(int, string, string)> UploadUserPicture(string userId, IFormFile file);
        Task<(int, string)> DeleteUserPicture(string userId);

        // Token oluşturma metodu diğer bileşenler tarafından kullanılabilir
        string GenerateToken(IEnumerable<Claim> claims);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _UnitOfWork;
        public AuthService(UserManager<AppUser> userManager, IConfiguration configuration, ISmsService smsService, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _configuration = configuration;
            _UnitOfWork = unitOfWork;
        }

        public async Task<(int, string)> Registeration(RegistrationModel model)
        {
            // Kullanıcı adı kontrolü
            var userExists = await _userManager.FindByNameAsync(model.Username);
            if (userExists != null)
            {
                return (0, Messages.User_Already_Exists_TR);
            }

            // E-posta kontrolü
            var emailExists = await _userManager.FindByEmailAsync(model.Email);
            if (emailExists != null)
            {
                return (1, Messages.Email_Already_Exists_TR);
            }

            // Telefon numarası kontrolü (custom query)
            var phoneNumberExists = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);
            if (phoneNumberExists != null)
            {
                return (2, Messages.Phone_Already_Exists_TR);
            }

            AppUser user = new()
            {
                Status = false,
                Email = model.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Username,
                FullName = model.Name,
                PhoneNumber = model.PhoneNumber,
                Picture = ""
            };

            var createUserResult = await _userManager.CreateAsync(user, model.Password);
            if (!createUserResult.Succeeded)
            {
                var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
                return (3, $"{Messages.User_Registration_Failed_TR}: {errors}");
            }
            else
            {
                return (4, Messages.User_Created_Successfully_TR);
            }
        }

        // Login ve diğer metodlar `GenerateToken` metodunu çağırarak token oluşturur
        public async Task<(int, string)> Login(LoginModel model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR);
            }
            if (!user.Status)
            {
                return (1, Messages.Account_Not_Activated_TR);
            }
            if (!await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return (2, Messages.Password_Failed_TR);
            }
            if (user.TwoFactorEnabled)
            {
                Random rnd = new();
                var _SmsModel = new SmsSendModel
                {
                    PhoneNumber = user.PhoneNumber,
                    Message = rnd.Next(1000, 9999).ToString(),
                };
                //await _SmsService.SendSmsAsync(_SmsModel);
                var smsotp = new SmsOTP
                {
                    Message = Messages.Sms_Sended,
                    Code = rnd.Next(0, 9999).ToString(),
                    Status = false,
                    CreatedBy = Guid.Parse(user.Id),
                };
                await _UnitOfWork.Repository<SmsOTP>().AddAsync(smsotp);
                await _UnitOfWork.Save(new CancellationToken());
                return (3, Messages.TwoFactor_Code_Sent_TR);
            }
            var userRoles = await _userManager.GetRolesAsync(user);
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.GivenName, user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            authClaims.AddRange(userRoles.Select(userRole => new Claim(ClaimTypes.Role, userRole)));
            string token = GenerateToken(authClaims);
            return (4, token);
        }

        // Token oluşturma metodu
        public string GenerateToken(IEnumerable<Claim> claims)
        {
            var tokenOptions = _configuration.GetSection("TokenOptions").Get<TokenOptionsModel>();
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.SecurityKey));
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = tokenOptions.Issuer,
                Audience = tokenOptions.Audience,
                Expires = DateTime.UtcNow.AddMinutes(tokenOptions.AccessTokenExpiration),
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(claims)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<(int, string, string)> UploadUserPicture(string userId, IFormFile file)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR, null);
            }
            if (file == null || file.Length == 0)
            {
                return (0, Messages.File_Not_Found_TR, null);
            }
            var baseDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
            var uploadFolderPath = Path.Combine(baseDirectory, "Shift_System_UI", "wwwroot", "Uploads");
            Directory.CreateDirectory(uploadFolderPath); // Klasör yoksa oluştur
                                                         // Eski resmi sil
            if (!string.IsNullOrEmpty(user.Picture))
            {
                var oldFilePath = Path.Combine(uploadFolderPath, Path.GetFileName(user.Picture));
                if (File.Exists(oldFilePath))
                {
                    File.Delete(oldFilePath);
                }
            }
            // Yeni dosyayı yükle
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadFolderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            user.Picture = $"/Uploads/{fileName}";
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Resim güncellenemedi: {errors}", null);
            }
            //Resim başarıyla yüklendi.
            return (1, Messages.Image_Upload_Success_TR, user.Picture);
        }

        public async Task<(int, string)> DeleteUserPicture(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR);
            }
            if (string.IsNullOrEmpty(user.Picture))
            {
                return (0, Messages.File_Not_Found_TR);
            }
            var baseDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
            var uploadFolderPath = Path.Combine(baseDirectory, "Shift_System_UI", "wwwroot", "Uploads");
            var filePath = Path.Combine(uploadFolderPath, Path.GetFileName(user.Picture));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            else
            {
                return (0, Messages.File_Not_Found_TR);
            }

            user.Picture = string.Empty;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Resim silinemedi: {errors}");
            }

            return (1, Messages.File_Deleted_Success_TR);
        }

        public async Task<(int, string)> UpdateUser(string userId, UpdateUserModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR);
            }

            user.FullName = $"{model.FirstName} {model.LastName}";
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Kullanıcı bilgileri güncellenemedi: {errors}");
            }

            return (1, Messages.User_Update_Success_TR);
        }

        public async Task<(int, string)> ChangePassword(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, Messages.User_Not_Found_TR);

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Şifre değişikliği başarısız: {errors}");
            }

            return (1, Messages.Password_Change_Success_TR);
        }

        public async Task<(int, UserInfoModel)> GetUserInfo(string userId)
        {
            var baseUrl = _configuration.GetValue<string>("BaseUIUrl");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, null);

            var userInfo = new UserInfoModel
            {
                FirstName = user.FullName.Split(' ')[0],
                LastName = user.FullName.Split(' ')[1],
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePicture = $"{baseUrl}{user.Picture}"
            };

            return (1, userInfo);
        }

    }
}
