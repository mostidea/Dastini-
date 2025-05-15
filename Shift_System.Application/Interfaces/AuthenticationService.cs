using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.DTOs.Email;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
  public class AuthenticationService
  {
    private readonly UserManager<AppUser> _UserManager;
    private readonly SignInManager<AppUser> _SignInManager;
    private readonly IEmailService _EmailService;
    private readonly IHttpContextAccessor _HttpContextAccessor;
    private readonly IUserLogSaveService _UserLogSaveService;
    private readonly ISmsService _SmsService;

    public AuthenticationService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService, IHttpContextAccessor httpContextAccessor, IUserLogSaveService userLogSaveService, ISmsService smsService)
    {
      _UserManager = userManager;
      _SignInManager = signInManager;
      _EmailService = emailService;
      _HttpContextAccessor = httpContextAccessor;
      _UserLogSaveService = userLogSaveService;
      _SmsService = smsService;
    }

    public async Task<JsonResult> Login(string phone, string password)
    {
      var user = _UserManager.Users.FirstOrDefault(u => u.PhoneNumber == phone);
      if (user == null)
        return new JsonResult(new { success = false, message = Messages.User_Not_Found_TR });

      if (!user.EmailConfirmed)
        return new JsonResult(new { success = false, message = Messages.Account_Not_Activated_TR });

      if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
        return new JsonResult(new { success = false, message = "Hesabınız kilitlenmiştir. Lütfen sonra tekrar deneyin." });

      var result = await _SignInManager.CheckPasswordSignInAsync(user, password, true);
      if (!result.Succeeded)
      {
        int failedAttempts = await _UserManager.GetAccessFailedCountAsync(user);
        int maxAttempts = 5;
        int remainingAttempts = maxAttempts - failedAttempts;
        bool isLockedOut = await _UserManager.IsLockedOutAsync(user);

        if (isLockedOut)
          return new JsonResult(new { success = false, message = "Hesabınız kilitlendi!" });

        return new JsonResult(new { success = false, message = $"{Messages.Password_Failed_TR} Kalan deneme hakkı: {remainingAttempts}" });
      }

      var roles = await _UserManager.GetRolesAsync(user);
      if (roles == null || !roles.Any())
      {
        var otpCode = new Random().Next(100000, 999999);
        user.OTPCode = otpCode;
        await _UserManager.UpdateAsync(user);

        SmsSendModel _smsSendModel = new SmsSendModel
        {
          PhoneNumber = user.PhoneNumber,
          Message = $"{otpCode} Giriş OTP Kodunuzdur"
        };
        await _SmsService.SendSmsAsync(_smsSendModel);

        return new JsonResult(new
        {
          success = true,
          message = "OTP kodunuz gönderildi. Lütfen doğrulayın.",
          step = "verify",
          phone = user.PhoneNumber
        });
      }
      else
      {
        await _SignInManager.SignInAsync(user, true);
        bool isPanel = roles.Any(role => role == "SuperAdmin" || role == "Dealer" || role == "Admin");
        return new JsonResult(new
        {
          success = true,
          redirectUrl = isPanel ? "/Panel/Home/" : "/Home/Index/"
        });
      }
    }

    public async Task<JsonResult> Register(RegistrationModel model)
    {

      var existingUserByEmail = await _UserManager.FindByEmailAsync(model.Email);
      if (existingUserByEmail != null)
      {
        return new JsonResult(new { success = false, message = Messages.Email_Already_Exists_TR });
      }

      var existingUserByPhoneNumber = _UserManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);
      if (existingUserByPhoneNumber != null)
      {
        return new JsonResult(new { success = false, message = Messages.Phone_Already_Exists_TR });
      }
      // Benzersiz kullanıcı adı üret (MobileXXXX)
      string generatedUsername;
      int tryCount = 0;
      do
      {
        generatedUsername = "Web" + new Random().Next(1000, 9999);
        tryCount++;

        if (tryCount > 10)
        {
          return new JsonResult(new { success = false, message = "Benzersiz kullanıcı adı oluşturulamadı." });
        }

      } while (await _UserManager.FindByNameAsync(generatedUsername) != null);

      var user = new AppUser
      {
        UserName = generatedUsername,
        FullName = model.Name + " " + model.Surname,
        Email = model.Email,
        PhoneNumber = model.PhoneNumber,
        Picture = ""
      };

      var result = await _UserManager.CreateAsync(user, model.Password);
      if (result.Succeeded)
      {
        var token = await _UserManager.GenerateEmailConfirmationTokenAsync(user);

        var request = _HttpContextAccessor.HttpContext.Request;
        var baseUrl = $"{request.Scheme}://{request.Host}";
        var callbackUrl = $"{baseUrl}/Panel/Auth/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}";

        var emailRequest = new EmailRequestDto
        {
          To = user.Email,
          Subject = "Hesap Doğrulama",
          Body = $"Merhaba {user.FullName},<br><br>Hesabınızı doğrulamak için <a href='{callbackUrl}'>buraya tıklayın</a>.<br><br>Teşekkürler!"
        };

        await _EmailService.SendAsync(emailRequest);

        return new JsonResult(new { success = true, message = Messages.User_Created_Successfully_TR + " Lütfen e-postanıza gönderilen bağlantı ile hesabınızı doğrulayın!" });
      }

      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return new JsonResult(new { success = false, message = $"Kayıt işlemi başarısız: {errors}" });
    }

    public async Task<JsonResult> ForgotPassword(string email)
    {
      var user = await _UserManager.FindByEmailAsync(email);
      if (user == null)
      {
        return new JsonResult(new { success = false, message = "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı." });
      }
      var token = await _UserManager.GeneratePasswordResetTokenAsync(user);

      var request = _HttpContextAccessor.HttpContext.Request;
      var baseUrl = $"{request.Scheme}://{request.Host}";
      var callbackUrl = $"{baseUrl}/Panel/Auth/ResetPassword?userId={user.Id}&token={Uri.EscapeDataString(token)}";

      // **E-posta Gönderme**
      var emailRequest = new EmailRequestDto
      {
        To = user.Email,
        Subject = "📢 Şifre Sıfırlama Talebi",
        Body = $@"
                <div style='display:block; font-family: Arial, sans-serif;'>
                    <h2 style='color:#333;'>Şifre Sıfırlama Talebi</h2>
                    <p style='font-size:16px; color:#800080;'>
                        Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayın:
                    </p>
                    <p style='font-size:18px; font-weight:bold;'>
                        <a href='{callbackUrl}' style='text-decoration:none; color:#007bff;'>🔗 Şifre Sıfırla</a>
                    </p>
                    <br/>
                    <p style='font-size:14px; color:red;'>
                        ⚠️ <b>Bu bağlantı 15 dakika</b> boyunca geçerlidir.
                    </p>
                </div>"
      };
      try
      {
        await _EmailService.SendAsync(emailRequest);
        await _UserLogSaveService.SaveLog(user.Id, Guid.Parse(StaticValueHelpers.ForgotPasswordOperationTypeId));
        return new JsonResult(new { success = true, message = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi. Bağlantı 15 dakika boyunca geçerlidir!" });
      }
      catch (Exception ex)
      {
        return new JsonResult(new { success = false, message = $"E-posta gönderilemedi: {ex.Message}" });
      }
    }

    public async Task<JsonResult> UpdateUserInfo(string userId, string firstName, string lastName, string email, string phoneNumber)
    {
      var user = await _UserManager.FindByIdAsync(userId);
      if (user == null)
      {
        return new JsonResult(new { success = false, message = Messages.User_Not_Found_TR });
      }
      bool isEmailChanged = !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);
      if (isEmailChanged)
      {
        var emailExists = await _UserManager.Users.AnyAsync(u => u.Email == email && u.Id != userId);
        if (emailExists)
        {
          return new JsonResult(new { success = false, message = Messages.Email_Already_Exists_TR });
        }
      }
      bool isPhoneChanged = !string.Equals(user.PhoneNumber, phoneNumber, StringComparison.OrdinalIgnoreCase);
      if (isPhoneChanged)
      {
        var phoneExists = await _UserManager.Users.AnyAsync(u => u.PhoneNumber == phoneNumber && u.Id != userId);
        if (phoneExists)
        {
          return new JsonResult(new { success = false, message = Messages.Phone_Already_Exists_TR });
        }
      }
      user.FullName = $"{firstName} {lastName}";
      user.PhoneNumber = phoneNumber;
      if (isEmailChanged)
      {
        user.Email = email;
        user.EmailConfirmed = false;
        var token = await _UserManager.GenerateEmailConfirmationTokenAsync(user);
        var request = _HttpContextAccessor.HttpContext.Request;
        var baseUrl = $"{request.Scheme}://{request.Host}";
        var callbackUrl = $"{baseUrl}/Panel/Auth/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}";
        var emailRequest = new EmailRequestDto
        {
          To = user.Email,
          Subject = "📧 Yeni E-Posta Adresi Doğrulama",
          Body = $@"
            <div style='font-family: Arial, sans-serif;'>
                <h2>E-Posta Güncelleme İşlemi</h2>
                <p>Merhaba {user.FullName},</p>
                <p>Yeni e-posta adresinizi doğrulamak için aşağıdaki bağlantıya tıklayın:</p>
                <p style='font-size:18px; font-weight:bold;'>
                    <a href='{callbackUrl}' style='text-decoration:none; color:#007bff;'>🔗 E-Postayı Doğrula</a>
                </p>
                <br/>
                <p style='color:red;'>⚠️ Bu bağlantı 15 dakika boyunca geçerlidir.</p>
            </div>"
        };
        await _EmailService.SendAsync(emailRequest);
      }
      var result = await _UserManager.UpdateAsync(user);
      if (result.Succeeded)
      {
        string successMessage = Messages.User_Update_Success_TR;
        if (isEmailChanged)
        {
          successMessage += " Yeni e-posta adresinizi doğrulamanız gerekiyor!";
        }
        return new JsonResult(new { success = true, message = successMessage });
      }
      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return new JsonResult(new { success = false, message = $"Güncelleme işlemi başarısız: {errors}" });
    }

    public async Task<JsonResult> VerifyOtp(string phone, int otpCode)
    {
      var user = await _UserManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phone);
      if (user == null)
        return new JsonResult(new { success = false, message = Messages.User_Not_Found_TR });

      if (user.OTPCode != otpCode)
        return new JsonResult(new { success = false, message = "Girilen OTP kodu hatalı!" });

      user.OTPCode = null;
      await _UserManager.UpdateAsync(user);

      await _SignInManager.SignInAsync(user, true);

      var roles = await _UserManager.GetRolesAsync(user);
      bool isPanel = roles.Any(role => role == "SuperAdmin" || role == "Dealer" || role == "Admin");

      return new JsonResult(new { success = true, redirectUrl = isPanel ? "/Panel/Home/" : "/Home/Index/" });
    }

  }
}
