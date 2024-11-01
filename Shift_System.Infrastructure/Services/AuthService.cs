using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shift_System.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task<(int, string)> Registeration(RegistrationModel model, string role)
        {
            var userExists = await userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return (0, Messages.User_Already_Exists_TR);

            AppUser user = new()
            {
                Email = model.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Username,
                FullName = model.Name
            };

            var createUserResult = await userManager.CreateAsync(user, model.Password);
            if (!createUserResult.Succeeded)
                return (0, Messages.User_Registration_Failed_TR);

            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

            if (await roleManager.RoleExistsAsync(UserRoles.User))
                await userManager.AddToRoleAsync(user, role);

            return (1, Messages.User_Created_Successfully_TR);
        }

        public async Task<(int, string)> Login(LoginModel model)
        {
            var user = await userManager.FindByNameAsync(model.Username);

            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR);
            }

            if (!await userManager.CheckPasswordAsync(user, model.Password))
            {
                return (0, Messages.Password_Failed_TR);
            }

            var userRoles = await userManager.GetRolesAsync(user);
            var authClaims = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, user.Id),
               new (ClaimTypes.Name, user.UserName),
               new (ClaimTypes.Email, user.Email),
               new (ClaimTypes.GivenName, user.FullName),
                new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new(ClaimTypes.Role, userRole));
                //authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                //MicroService role bazlı erişim için
                //authClaims.Add(new Claim("Role", userRole));
            }

            string token = GenerateToken(authClaims);
            return (1, token);
        }


        private string GenerateToken(IEnumerable<Claim> claims)
        {
            // appsettings.json'dan TokenOptions değerlerini alma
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
            var user = await userManager.FindByIdAsync(userId);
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
            var result = await userManager.UpdateAsync(user);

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
            var user = await userManager.FindByIdAsync(userId);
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
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Resim silinemedi: {errors}");
            }

            return (1, Messages.File_Deleted_Success_TR);
        }

        public async Task<(int, string)> UpdateUser(string userId, UpdateUserModel model)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (0, Messages.User_Not_Found_TR);
            }

            user.FullName = $"{model.FirstName} {model.LastName}";
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Kullanıcı bilgileri güncellenemedi: {errors}");
            }

            return (1, Messages.User_Update_Success_TR);
        }

        public async Task<(int, string)> ChangePassword(string userId, string currentPassword, string newPassword)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, Messages.User_Not_Found_TR);

            var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Şifre değişikliği başarısız: {errors}");
            }

            return (1, Messages.Password_Change_Success_TR);
        }

        public async Task<(int, UserInfoModel)> GetUserInfo(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, null);

            var userInfo = new UserInfoModel
            {
                FirstName = user.FullName.Split(' ')[0],
                LastName = user.FullName.Split(' ')[1],
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return (1, userInfo);
        }

    }
}