using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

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
    string GenerateToken(IEnumerable<Claim> claims);
  }

  public class AuthService : IAuthService
  {
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _Configuration;
    private readonly ISmsService _SmsService;
    public AuthService(UserManager<AppUser> userManager, IConfiguration configuration, ISmsService smsService)
    {
      _userManager = userManager;
      _Configuration = configuration;
      _SmsService = smsService;
    }

    public async Task<(int, string)> Registeration(RegistrationModel model)
    {
      if (model.Password != model.ConfirmPassword)
      {
        return (-1, Messages.PasswordConfirmMismatch_TR);
      }
      var emailExists = await _userManager.FindByEmailAsync(model.Email);
      if (emailExists != null)
      {
        return (1, Messages.Email_Already_Exists_TR);
      }
      var phoneNumberExists = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);
      if (phoneNumberExists != null)
      {
        return (2, Messages.Phone_Already_Exists_TR);
      }
      string generatedUsername;
      int retryCount = 0;
      do
      {
        generatedUsername = "Mobile" + new Random().Next(1000, 9999);
        retryCount++;

        if (retryCount > 10)
          return (5, Messages.User_Registration_Failed_TR + ": Benzersiz kullanıcı adı oluşturulamadı.");

      } while (await _userManager.FindByNameAsync(generatedUsername) != null);

      AppUser user = new()
      {
        Email = model.Email,
        SecurityStamp = Guid.NewGuid().ToString(),
        UserName = generatedUsername,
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

      return (4, Messages.User_Created_Successfully_TR);
    }

    public async Task<(int, string)> Login(LoginModel model)
    {
      var user = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.Phone);
      if (user == null)
      {
        return (0, Messages.User_Not_Found_TR);
      }
      if (!user.EmailConfirmed)
      {
        return (1, Messages.Account_Not_Activated_TR);
      }

      if (!await _userManager.CheckPasswordAsync(user, model.Password))
      {
        return (2, Messages.Password_Failed_TR);
      }
      var userRoles = await _userManager.GetRolesAsync(user);
      if (userRoles == null || !userRoles.Any())
      {
        var otpCode = new Random().Next(100000, 999999);
        user.OTPCode = otpCode;
        await _userManager.UpdateAsync(user);
        SmsSendModel _smsSendModel = new SmsSendModel
        {
          PhoneNumber = user.PhoneNumber,
          Message = $"{otpCode} Giris OTP Kodunuzdur."
        };
        await _SmsService.SendSmsAsync(_smsSendModel);
        var otpJson = new
        {
          success = true,
          message = "OTP kodunuz gönderildi. Lütfen doğrulayın.",
          step = "verify",
          phone = user.PhoneNumber
        };
        return (6, System.Text.Json.JsonSerializer.Serialize(otpJson));
      }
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

    public string GenerateToken(IEnumerable<Claim> claims)
    {
      var tokenOptions = _Configuration.GetSection("TokenOptions").Get<TokenOptionsModel>();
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
      var baseUrl = _Configuration.GetValue<string>("BaseUIUrl");
      var user = await _userManager.FindByIdAsync(userId);
      if (user == null)
        return (0, null);
      var userInfo = new UserInfoModel
      {
        FirstName = user.FullName.Split(' ')[0],
        LastName = user.FullName.Split(' ')[1],
        Email = user.Email,
        PhoneNumber = user.PhoneNumber
        //ProfilePicture = $"{baseUrl}{user.Picture}"
      };
      return (1, userInfo);
    }

  }
}
