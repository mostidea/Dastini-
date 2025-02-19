using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Text;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    public class AuthController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(SignInManager<AppUser> signInManager, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _httpClient = httpClientFactory.CreateClient("ApiClient");
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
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
            if (!user.Status)
            {
                return Json(new { success = false, message = Messages.Account_Not_Activated_TR });
            }
            var result = await _signInManager.PasswordSignInAsync(username, password, true, true);
            if (!result.Succeeded)
            {
                return Json(new { success = false, message = Messages.Password_Failed_TR });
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

        [HttpGet]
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
                Status = false,
                UserName = model.Username,
                FullName = model.Name + " " + model.Surname,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Picture = ""
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // Başarılı kayıt sonrası giriş yapma
                //await _signInManager.SignInAsync(user, isPersistent: false);
                return Json(new { success = true, message = Messages.User_Created_Successfully_TR });
            }
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Json(new { success = false, message = $"Kayıt işlemi başarısız: {errors}" });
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
            // Kullanıcıyı sistemden çıkart
            var result = _signInManager.SignOutAsync();
            if (result.IsCompleted)
            {
                // Oturumu temizle
                _httpContextAccessor.HttpContext.Session.Clear();
                // Tüm çerezleri temizle
                if (_httpContextAccessor.HttpContext.Request.Cookies.Count > 0)
                {
                    var cookies = _httpContextAccessor.HttpContext.Request.Cookies.Keys;
                    foreach (var cookie in cookies)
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

    }
}
