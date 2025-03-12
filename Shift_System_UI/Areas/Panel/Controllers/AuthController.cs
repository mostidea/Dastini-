using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shift_System.Application.DTOs.Email;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")] // Bu satır çok önemli!
  public class AuthController : Controller
  {
    private readonly SignInManager<AppUser> _signInManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _Configuration;

    public AuthController(SignInManager<AppUser> signInManager, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, UserManager<AppUser> userManager, IConfiguration configuration)
    {
      _signInManager = signInManager;
      _httpClient = httpClientFactory.CreateClient("ApiClient");
      _httpContextAccessor = httpContextAccessor;
      _userManager = userManager;
      _Configuration = configuration;
    }

    [HttpPost]
    public async Task<JsonResult> ChangePassword(string currentPassword, string newPassword)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }
      var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
      if (result.Succeeded)
      {
        if (user.FirstLogin != false)
        {
          user.FirstLogin = false; // FirstLogin değerini false olarak ayarla
          var updateResult = await _userManager.UpdateAsync(user); // Kullanıcıyı güncelle
          if (!updateResult.Succeeded)
          {
            var updateErrors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
            return Json(new { success = false, message = $"Kullanıcı güncelleme hatası: {updateErrors}" });
          }
        }
        await _signInManager.RefreshSignInAsync(user); // Kullanıcının oturumunu güncelle
        return Json(new { success = true, message = Messages.Password_Change_Success_TR });
      }
      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return Json(new { success = false, message = $"Şifre değiştirme işlemi başarısız: {errors}" });
    }

    [HttpGet]
    public async Task<JsonResult> GetUserInfo()
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }
      var userInfo = new
      {
        FirstName = user.FullName.Split(' ').FirstOrDefault(),
        LastName = user.FullName.Contains(' ') ? user.FullName.Split(' ').LastOrDefault() : "",
        Email = user.Email ?? string.Empty,
        PhoneNumber = user.PhoneNumber ?? string.Empty,
        Picture = user.Picture?.ToString()
      };
      return Json(new { success = true, data = userInfo });
    }

    [HttpPost]
    public async Task<JsonResult> UpdateUserInfo(string firstName, string lastName, string email, string phoneNumber)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }
      user.FullName = $"{firstName} {lastName}";
      user.Email = email;
      user.PhoneNumber = phoneNumber;
      var result = await _userManager.UpdateAsync(user);
      if (result.Succeeded)
      {
        return Json(new { success = true, message = Messages.User_Update_Success_TR });
      }
      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return Json(new { success = false, message = $"Güncelleme işlemi başarısız: {errors}" });
    }

    [HttpPost]
    public async Task<JsonResult> UploadUserPicture(IFormFile file)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }
      if (file == null || file.Length == 0)
      {
        return Json(new { success = false, message = Messages.File_Not_Found_TR });
      }
      var uploadFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
      Directory.CreateDirectory(uploadFolderPath); // Klasör yoksa oluştur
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
        return Json(new { success = false, message = $"Resim yüklenemedi: {errors}" });
      }
      return Json(new { success = true, message = Messages.Image_Upload_Success_TR, path = user.Picture });
    }

    [HttpPost]
    public async Task<JsonResult> DeleteUserPicture()
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }
      if (string.IsNullOrEmpty(user.Picture))
      {
        return Json(new { success = false, message = Messages.File_Not_Found_TR });
      }
      // wwwroot/Uploads klasöründeki dosya yolunu belirle
      var baseDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
      var filePath = Path.Combine(baseDirectory, Path.GetFileName(user.Picture));
      // Dosyanın gerçekten var olup olmadığını kontrol et ve sil
      if (System.IO.File.Exists(filePath))
      {
        System.IO.File.Delete(filePath); // Dosyayı sil
      }
      else
      {
        return Json(new { success = false, message = Messages.File_Not_Found_TR });
      }
      // Kullanıcı verisini güncelle
      user.Picture = string.Empty;
      var result = await _userManager.UpdateAsync(user);
      if (!result.Succeeded)
      {
        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        return Json(new { success = false, message = $"Resim silinemedi: {errors}" });
      }
      return Json(new { success = true, message = Messages.File_Deleted_Success_TR });
    }

    [HttpGet]
    [AllowAnonymous]
    [Route("/Panel/Account/Login/")]
    public IActionResult Login()
    {
      //string returnUrl = null
      //if (!string.IsNullOrEmpty(returnUrl) && returnUrl.Length > 2000)
      //{ return RedirectToAction("Index", "Home"); //}
      //ViewData["ReturnUrl"] = returnUrl;
      return View();
    }


    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string username, string password)
    {
      var user = await _userManager.FindByNameAsync(username);
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }



      if (!user.EmailConfirmed)
      {
        return Json(new { success = false, message = Messages.Account_Not_Activated_TR });
      }

      if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
      {
        return Json(new
        {
          success = false,
          message = "Hesabınız kilitlenmiştir. Lütfen 15 dakika sonra tekrar deneyin."
        });
      }

      var result = await _signInManager.PasswordSignInAsync(username, password, true, true);

      if (!result.Succeeded)
      {
        int failedAttempts = await _userManager.GetAccessFailedCountAsync(user); // Başarısız giriş sayısını al
        int maxAttempts = 5; // Maksimum başarısız giriş hakkı (uygulama ayarlarından da alabilirsin)
        int remainingAttempts = maxAttempts - failedAttempts; // Kalan giriş hakkı

        bool isLockedOut = await _userManager.IsLockedOutAsync(user); // Hesap kitlendi mi kontrol et

        if (isLockedOut)
        {
          return Json(new
          {
            success = false,
            message = "Hesabınız çok fazla yanlış giriş nedeniyle kilitlenmiştir!"
          });
        }

        return Json(new
        {
          success = false,
          message = $"{Messages.Password_Failed_TR} Kalan deneme hakkı: {remainingAttempts}"
        });
      }

      try
      {
        var roles = await _userManager.GetRolesAsync(user);
        bool isPanel = roles.Any(role => role == "SuperAdmin" || role == "Dealer" || role == "Admin");
        return Json(new { success = true, redirectUrl = isPanel ? "/Panel/Home/" : "/Home/Index/" });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = Messages.Operation_Failed_TR + " " + ex.Message });
      }
    }




    // 📌 GET: Kilit açma sayfasını görüntüleme
    [HttpGet]
    [AllowAnonymous]
    public IActionResult UnlockAccount()
    {
      return View();
    }

    // 📌 POST: Kullanıcı bilgilerini doğrulayarak kilidi açma işlemi
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> UnlockAccount(UnlockAccountViewModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      var user = await _userManager.FindByEmailAsync(model.Email);
      if (user == null)
      {
        ViewBag.Message = "Kullanıcı bulunamadı.";
        return View(model);
      }

      // Kullanıcının girdiği bilgileri doğruluyoruz
      if (user.PhoneNumber != model.PhoneNumber ||
          user.UserName != model.UserName ||
          user.Email != model.Email ||
          user.FullName != model.FullName)
      {
        ViewBag.Message = "Girilen bilgiler hatalı. Lütfen tekrar deneyin.";
        return View(model);
      }

      // Eğer hesap kilitliyse, kilidi aç ve başarısız giriş sayısını sıfırla
      if (await _userManager.IsLockedOutAsync(user))
      {
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
        await _userManager.ResetAccessFailedCountAsync(user);
        ViewBag.Message = "Hesap kilidiniz kaldırıldı. Şimdi giriş yapabilirsiniz.";
        ViewBag.Success = true;
        return View();
      }

      ViewBag.Message = "Hesabınız zaten açık.";
      return View(model);
    }


    // Kullanıcının bilgilerini doğrulaması için ViewModel
    public class UnlockAccountViewModel
    {
      [Required]
      [EmailAddress]
      public string Email { get; set; }

      [Required]
      public string UserName { get; set; }

      [Required]
      public string FullName { get; set; } // Ad ve Soyad

      [Required]
      [Phone]
      public string PhoneNumber { get; set; }
    }



    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
      return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<JsonResult> Register(RegistrationModel model)
    {
      // Kullanıcı adı kontrolü
      var existingUserByUsername = await _userManager.FindByNameAsync(model.Username);
      if (existingUserByUsername != null)
      {
        return Json(new { success = false, message = Messages.User_Already_Exists_TR });
      }
      // E-posta kontrolü
      var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
      if (existingUserByEmail != null)
      {
        return Json(new { success = false, message = Messages.Email_Already_Exists_TR });
      }
      // Telefon numarası kontrolü (custom query)
      var existingUserByPhoneNumber = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);
      if (existingUserByPhoneNumber != null)
      {
        return Json(new { success = false, message = Messages.Phone_Already_Exists_TR });
      }
      var user = new AppUser
      {
        UserName = model.Username,
        FullName = model.Name + " " + model.Surname,
        Email = model.Email,
        PhoneNumber = model.PhoneNumber,
        Picture = ""
      };
      var result = await _userManager.CreateAsync(user, model.Password);
      if (result.Succeeded)
      {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var callbackUrl = Url.Action("ConfirmEmail", "Auth", new { userId = user.Id, token }, protocol: HttpContext.Request.Scheme);

        await SendConfirmationEmail(user.Email, callbackUrl);
        return Json(new { success = true, message = Messages.User_Created_Successfully_TR + " Lütfen e-postanıza gönderilen bağlantı ile hesabınızı doğrulayın! Spam (Gereksiz) klasörünü kontrol ediniz!" });
      }
      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return Json(new { success = false, message = $"Kayıt işlemi başarısız: {errors}" });
    }

    private async Task SendConfirmationEmail(string email, string callbackUrl)
    {
      var smtpSettings = _Configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

      var mailMessage = new MailMessage
      {
        From = new MailAddress(smtpSettings.SenderEmail, smtpSettings.SenderName),
        Subject = "E-posta Doğrulama",
        Body = $"<p>Lütfen e-posta adresinizi doğrulamak için aşağıdaki bağlantıya tıklayın:</p> <a href='{callbackUrl}'>E-posta Doğrula</a>",
        IsBodyHtml = true
      };

      mailMessage.To.Add(email);

      using var client = new SmtpClient(smtpSettings.Server, smtpSettings.Port)
      {
        Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password),
        EnableSsl = smtpSettings.EnableSsl
      };

      await client.SendMailAsync(mailMessage);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
      if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
        return BadRequest("Geçersiz istek.");

      var user = await _userManager.FindByIdAsync(userId);
      if (user == null)
        return BadRequest("Kullanıcı bulunamadı.");

      var result = await _userManager.ConfirmEmailAsync(user, token);
      if (result.Succeeded)
      {
        await _userManager.UpdateAsync(user);
        return View("ConfirmEmailSuccess"); // Onaylandı sayfasına yönlendir
      }
      var errors = string.Join(", ", result.Errors.Select(e => e.Description));
      return BadRequest($"E-posta doğrulama başarısız oldu: {errors}");
    }

    [HttpPost]
    [Authorize]
    public async Task<JsonResult> ApiLogin(string password)
    {
      if (string.IsNullOrEmpty(User.Identity?.Name))
      {
        return Json(new { success = false, message = Messages.Login_Failed_TR });
      }
      // Kimlik doğrulama başarılıysa, API'ye login isteği yap
      var loginModel = new LoginModel(User.Identity.Name, password, "");
      var content = new StringContent(JsonConvert.SerializeObject(loginModel), Encoding.UTF8, StaticValueHelpers.ContentType);
      var response = await _httpClient.PostAsync(ApiEndPoints.LoginEnddpoint, content);
      if (!response.IsSuccessStatusCode)
      {
        return Json(new { success = false, message = Messages.Login_Failed_TR });
      }
      // Yanıtı JSON olarak deserializ edelim
      var responseContent = await response.Content.ReadAsStringAsync();
      var loginResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
      // Token'ı al
      string _token = loginResponse?.token?.ToString();
      if (string.IsNullOrEmpty(_token))
      {
        return Json(new { success = false, message = Messages.Token_Could_Not_Be_Received_TR });
      }
      // Token'ı session'a kaydet
      _httpContextAccessor.HttpContext.Session.SetString(StaticValueHelpers.CookieTokenName, _token);
      // Token'ı cookie'ye kaydet
      _httpContextAccessor.HttpContext.Response.Cookies.Append(StaticValueHelpers.CookieTokenName, _token, new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict
      });
      // Token'ın başarıyla kaydedilip kaydedilmediğini kontrol et
      var testToken = _httpContextAccessor.HttpContext.Session.GetString(StaticValueHelpers.CookieTokenName);
      if (string.IsNullOrEmpty(testToken))
      {
        return Json(new { success = false, message = Messages.Jwt_Token_Storage_Failed_TR });
      }
      // Mesaj yoksa varsayılan başarı mesajı gönder
      return Json(new { success = true, message = loginResponse?.message?.ToString() ?? Messages.Token_Created_Success_TR, token = _token });
    }

    public JsonResult ApiConnectionStatus()
    {
      var testToken = _httpContextAccessor.HttpContext.Session.GetString(StaticValueHelpers.CookieTokenName);
      if (string.IsNullOrEmpty(testToken))
      {
        return Json(new { success = false, message = Messages.Jwt_Token_Storage_Failed_TR });
      }
      return Json(new { success = true });
    }

    [HttpGet]
    [Authorize]
    public IActionResult Logout()
    {
      var result = _signInManager.SignOutAsync();
      if (result.IsCompleted)
      {
        _httpContextAccessor.HttpContext.Session.Clear();
        var cultureCookieName = CookieRequestCultureProvider.DefaultCookieName;
        var cookies = _httpContextAccessor.HttpContext.Request.Cookies.Keys;
        foreach (var cookie in cookies)
        {
          if (cookie != cultureCookieName)
          {
            _httpContextAccessor.HttpContext.Response.Cookies.Delete(cookie);
          }
        }
        return Json(true);
      }
      return Json(false);
    }

    [AllowAnonymous]
    [Route("/Panel/Auth/AccessDenied")]
    public IActionResult PageDenied()
    {
      return View();
    }

    [AllowAnonymous]
    public IActionResult Page404()
    {
      return View();
    }







    [HttpPost]
    [AllowAnonymous]
    public async Task<JsonResult> ForgotPassword(string email)
    {
      var user = await _userManager.FindByEmailAsync(email);
      if (user == null)
      {
        return Json(new { success = false, message = "Bu e-posta adresine kayıtlı bir kullanıcı bulunamadı." });
      }

      var token = await _userManager.GeneratePasswordResetTokenAsync(user);
      var callbackUrl = Url.Action("ResetPassword", "Auth", new { userId = user.Id, token }, protocol: HttpContext.Request.Scheme);

      var smtpSettings = _Configuration.GetSection("SmtpSettings").Get<SmtpSettings>();

      var mailMessage = new MailMessage
      {
        From = new MailAddress(smtpSettings.SenderEmail, smtpSettings.SenderName),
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
        </div>",
        IsBodyHtml = true
      };

      mailMessage.To.Add(email);

      using var client = new SmtpClient(smtpSettings.Server, smtpSettings.Port)
      {
        Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password),
        EnableSsl = smtpSettings.EnableSsl
      };

      try
      {
        await client.SendMailAsync(mailMessage);
        return Json(new { success = true, message = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi. Bağlantı 15 dakika boyunca geçerlidir!" });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = $"E-posta gönderilemedi: {ex.Message}" });
      }
    }
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string userId, string token)
    {
      var model = new ResetPasswordModel { UserId = userId, Token = token };
      return View(model);
    }
    [HttpPost]
    [AllowAnonymous]
    public async Task<JsonResult> ResetPassword([FromBody] ResetPasswordModel model)
    {
      try
      {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null)
        {
          return Json(new { success = false, message = "Kullanıcı bulunamadı veya geçersiz istek!" });
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (result.Succeeded)
        {
          return Json(new { success = true, message = "Şifreniz başarıyla sıfırlandı. Giriş yapabilirsiniz!" });
        }

        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        return Json(new { success = false, message = $"Şifre sıfırlama başarısız: {errors}" });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = "İşlem sırasında bir hata oluştu: " + ex.Message });
      }
    }
    public class ResetPasswordModel
    {
      public string UserId { get; set; }
      public string Token { get; set; }
      public string NewPassword { get; set; }
    }

  }
}
