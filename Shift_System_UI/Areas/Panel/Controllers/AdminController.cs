using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.DTOs.Email;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Infrastructure.Services;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")] // Bu satır çok önemli!
  [Authorize(Roles = "SuperAdmin,UserAdmin")]
  public class AdminController : Controller
  {
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _DbContext;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ISmsService _SmsService;
    private readonly IWebHostEnvironment _env;
    private readonly IRoleAssignmentService _RoleAssignmentService;
    private readonly IUserCreateService _UserCreateService;
    private readonly IUserEditRoleService _UserEditRoleService;
    private readonly IUserManagementService _UserManagementService;
    private readonly IUserRoleService _UserRoleService;
    private readonly WebSiteSettingService _WebSiteSettingService;
    private readonly IUnitOfWork _UnitOfWork;

    public AdminController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext, IEmailService emailService,
IConfiguration configuration, IWebHostEnvironment env, ISmsService smsService, IRoleAssignmentService roleAssignmentService, IUserCreateService userCreateService, IUserEditRoleService userEditRoleService, IUserManagementService userManagementService, IUserRoleService userRoleService, WebSiteSettingService webSiteSettingService, IUnitOfWork unitOfWork)
    {
      _userManager = userManager;
      _roleManager = roleManager;
      _DbContext = dbContext;
      _emailService = emailService;
      _configuration = configuration;
      _env = env;
      _SmsService = smsService;
      _RoleAssignmentService = roleAssignmentService;
      _UserCreateService = userCreateService;
      _UserEditRoleService = userEditRoleService;
      _UserManagementService = userManagementService;
      _UserRoleService = userRoleService;
      _WebSiteSettingService = webSiteSettingService;
      _UnitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Page()
    {
      var superAdminUserName = User.Identity.Name;
      var model = await _RoleAssignmentService.GetRoleAssignmentViewModelAsync(superAdminUserName);
      return View(model);
    }

    [HttpGet]
    public JsonResult GetAdminUsers()
    {
      var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
      var adminUsers = _userManager.GetUsersInRoleAsync("Admin").Result
          .Select(u => new { u.Id, u.UserName }).Where(x => x.UserName != superadmin).ToList();
      return Json(adminUsers);
    }

    [HttpGet]
    public JsonResult GetUsersWithoutCreatedBy()
    {
      var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
      var users = _DbContext.Users.Where(u => u.CreatedBy == null && u.UserName != superadmin)
          .Select(u => new { u.Id, u.UserName }).ToList();
      return Json(users);
    }

    [HttpPost]
    public JsonResult AssignAdminToUser(string adminUserId, string targetUserId)
    {
      try
      {
        var targetUser = _DbContext.Users.FirstOrDefault(u => u.Id == targetUserId);
        if (targetUser != null)
        {
          targetUser.CreatedBy = Guid.Parse(adminUserId);
          _DbContext.SaveChanges();
          return Json(new { success = true, message = Messages.Assign_Success_To_Admin });
        }
        else
        {
          return Json(new { success = false, message = Messages.User_Not_Found_TR });
        }
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
      }
    }

    [HttpPost]
    public async Task<IActionResult> AssignRole(RoleAssignmentModel model)
    {
      if (!ModelState.IsValid)
      {
        // ModelState içindeki hataları loglayın veya hata mesajını gösterin
        foreach (var modelError in ModelState.Values.SelectMany(v => v.Errors))
        {
          Console.WriteLine(modelError.ErrorMessage); // Hata mesajını konsola yazdırabilirsiniz
        }

        TempData["Message"] = Messages.Invalid_Input_TR; // "Geçersiz model verisi!" yerine Messages sınıfı kullanıldı
        return RedirectToAction("Page");
      }

      var user = await _userManager.FindByNameAsync(model.Username);
      if (user == null)
      {
        TempData["Message"] = Messages.User_Not_Found_TR; // Kullanıcı bulunamadı mesajı
        return RedirectToAction("Page");
      }

      var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
      if (!roleExists)
      {
        TempData["Message"] = Messages.Role_Not_Found_TR; // Rol bulunamadı mesajı
        return RedirectToAction("Page");
      }

      var result = await _userManager.AddToRoleAsync(user, model.RoleName);
      if (result.Succeeded)
      {
        TempData["Message"] = Messages.Role_Assigned_Successfully_TR; // Rol başarıyla atandı mesajı
      }
      else
      {
        TempData["Message"] = Messages.Role_Assignment_Failed_TR; // Rol atama başarısız mesajı
      }

      return RedirectToAction("Page");
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole(string roleName)
    {
      if (string.IsNullOrWhiteSpace(roleName))
      {
        TempData["Message"] = Messages.Invalid_Input_TR; // Geçersiz giriş mesajı
        return RedirectToAction("Page");
      }
      var roleExists = await _roleManager.RoleExistsAsync(roleName);
      if (roleExists)
      {
        TempData["Message"] = Messages.Role_Already_Exists_TR; // Rol zaten var mesajı
        return RedirectToAction("Page");
      }
      var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
      if (result.Succeeded)
      {
        TempData["Message"] = Messages.Role_Created_Successfully_TR; // Rol başarıyla oluşturuldu mesajı
      }
      else
      {
        TempData["Message"] = Messages.Role_Creation_Failed_TR; // Rol oluşturma başarısız mesajı
      }
      return RedirectToAction("Page");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRole(string roleToDelete)
    {
      if (string.IsNullOrEmpty(roleToDelete))
      {
        TempData["Message"] = "Rol seçilmedi.";
        return RedirectToAction("Page"); // Yönlendirme işlemini güncelleyin.
      }
      var role = await _roleManager.FindByNameAsync(roleToDelete);
      if (role == null)
      {
        TempData["Message"] = "Rol bulunamadı.";
        return RedirectToAction("Page");
      }
      var result = await _roleManager.DeleteAsync(role);
      if (result.Succeeded)
      {
        TempData["Message"] = "Rol başarıyla silindi.";
      }
      else
      {
        TempData["Message"] = "Rol silinirken bir hata oluştu.";
      }
      return RedirectToAction("Page");
    }

    [HttpGet]
    public async Task<IActionResult> WebSiteSettings()
    {
      var defaultSettings = new List<WebSiteSetting>
    {
        new WebSiteSetting { Name = "Logo" },
        new WebSiteSetting { Name = "Başlık"},
        new WebSiteSetting { Name = "MağazaSözleşme", },
        new WebSiteSetting { Name = "MarketSözleşme", }
    };
      foreach (var setting in defaultSettings)
      {
        if (!await _DbContext.WebSiteSettings.AnyAsync(x => x.Name == setting.Name))
          await _DbContext.AddAsync(setting);
      }
      await _DbContext.SaveChangesAsync();
      return View(await _DbContext.WebSiteSettings.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> WebSiteSettingSave(Guid id, string value, IFormFile? file)
    {
      var result = await _WebSiteSettingService.UpdateSettingAsync(id, value, file);
      if (result.Success)
      {
        return Json(new { success = true, message = result.Message });
      }
      return Json(new { success = false, message = result.Message });
    }

    [HttpPost]
    public async Task<IActionResult> SendSingleEmail(string emailAddress, string subject, string content)
    {
      var request = new EmailRequestDto
      {
        From = _configuration["SmtpSettings:SendMailFromAddress"],
        To = emailAddress,
        Subject = subject,
        Body = content
      };
      try
      {
        await _emailService.SendAsync(request);
        return Json(new { success = true, message = Messages.Email_Sent_Success_TR });
      }
      catch
      {
        return Json(new { success = false, message = Messages.Email_Sent_Failed_TR });
      }
    }

    [HttpPost]
    public async Task<IActionResult> SendAllEmails(string subject, string content)
    {
      var allUsers = _userManager.Users.Select(u => u.Email).ToList();
      var fromAddress = _configuration["SmtpSettings:SendMailFromAddress"];
      try
      {
        await _emailService.SendToMultipleAsync(allUsers, subject, content, fromAddress);
        return Json(new { success = true, message = Messages.Email_Sent_Success_TR });
      }
      catch
      {
        return Json(new { success = false, message = Messages.Email_Sent_Failed_TR });
      }
    }

    [HttpPost]
    public async Task<IActionResult> SmsSend(SmsSendModel model)
    {
      await _SmsService.SendSmsAsync(model);
      return Json(true);
    }

    [HttpGet]
    public async Task<IActionResult> CreateUser()
    {
      var currentUser = await _userManager.GetUserAsync(User);
      bool isSuperAdmin = await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");
      List<IdentityRole> roles;
      if (isSuperAdmin)
      {
        roles = _roleManager.Roles.Where(x => x.Name != "SuperAdmin").ToList();
      }
      else
      {
        // SuperAdmin değilse, sadece SuperAdmin ve UserAdmin dışındaki rolleri getir
        roles = _roleManager.Roles
            .Where(r => r.Name != "SuperAdmin" && r.Name != "UserAdmin")
            .ToList();
      }
      if (roles == null || roles.Count == 0)
      {
        TempData["Message"] = Messages.Role_Not_Found_TR;
        return RedirectToAction("Page");
      }
      var _cityList = await _DbContext.Cities
.Select(x => new { x.Id, x.Name })
.ToListAsync();
      ViewBag.CityList = _cityList;
      var model = new CreateUserViewModel
      {
        Roles = roles
      };
      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserViewModel model)
    {
      var currentUsername = User.Identity.Name;
      var currentUserId = _userManager.GetUserId(User);
      var result = await _UserCreateService.CreateUserAsync(model, currentUsername, currentUserId);
      return Json(new { success = result.Success, message = result.Message });
    }

    [HttpGet]
    public async Task<IActionResult> GetDistricts(Guid cityId)
    {
      var districts = await _DbContext.Districts
          .Where(d => d.CityId == cityId)
          .Select(d => new { d.Id, d.Name })
          .ToListAsync();

      return Json(districts);
    }

    [HttpGet]
    public async Task<IActionResult> GetNeighbourhoods(Guid districtId)
    {
      var neighbourhoods = await _DbContext.Neighbourhoods
          .Where(n => n.DistrictId == districtId)
          .Select(n => new { n.Id, n.Name })
          .ToListAsync();

      return Json(neighbourhoods);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleUserStatus(Guid id, bool status)
    {
      var user = await _userManager.FindByIdAsync(id.ToString());
      if (user == null)
      {
        return Json(new { success = false, message = Messages.User_Not_Found_TR });
      }

      user.EmailConfirmed = status;

      if (await _userManager.IsLockedOutAsync(user))
      {
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
        await _userManager.ResetAccessFailedCountAsync(user);
      }

      var result = await _userManager.UpdateAsync(user);
      if (result.Succeeded)
      {
        return Json(new { success = true, message = Messages.User_Update_Success_TR });
      }
      else
      {
        return Json(new { success = false, message = Messages.User_Update_Failed_TR });
      }
    }

    [HttpGet]
    public async Task<IActionResult> UserEditRoles(Guid id)
    {
      var currentUser = await _userManager.GetUserAsync(User);
      var result = await _UserRoleService.GetUserRolesAsync(id, currentUser);
      if (!result.Success)
      {
        return Json(new { success = result.Success, message = result.Message });
      }
      return Json(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> UserEditRoles(UserRolesEditViewModelForWeb model)
    {
      var result = await _UserEditRoleService.EditUserRolesAsync(model);
      return Json(new { success = result.Success, message = result.Message });
    }

    [HttpGet]
    public async Task<IActionResult> UsersOfAdmin()
    {
      var currentUser = await _userManager.GetUserAsync(User);
      var isSuperAdmin = await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");
      var model = await _UserManagementService.GetUsersOfAdminAsync(currentUser, isSuperAdmin);
      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UnlockUser(string userId)
    {
      var user = await _userManager.FindByIdAsync(userId);
      user.LockoutEnd = null;
      _DbContext.Users.Update(user);
      await _DbContext.SaveChangesAsync();
      return Json(new { succeeded = true, message = Messages.UserBanRemove });
    }











    [HttpGet]
    public async Task<IActionResult> GetUserInfoByUserId(Guid id)
    {
      var _findUser = await _userManager.FindByIdAsync(id.ToString());
      var _findRoles = await _userManager.GetRolesAsync(_findUser);
      var _allRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
      ViewBag.UserRoles = _findRoles;
      ViewBag.AllRoles = _allRoles;
      return View(_findUser);
    }
    [HttpPost]
    public async Task<IActionResult> UpdateUserInfo(AppUser model)
    {
      var _findUser = await _userManager.FindByIdAsync(model.Id.ToString());
      if (_findUser == null)
      {
        return Json(new { success = false, message = "Kullanıcı bulunamadı." });
      }
      bool emailChanged = !_findUser.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase);
      if (emailChanged)
      {
        bool emailExists = await _userManager.Users.AnyAsync(u => u.Email == model.Email && u.Id != model.Id);
        if (emailExists)
        {
          return Json(new { success = false, message = "Bu e-posta adresi zaten kullanımda." });
        }
      }
      _findUser.FullName = model.FullName;
      _findUser.PhoneNumber = model.PhoneNumber;
      _findUser.EmailConfirmed = model.EmailConfirmed;
      if (emailChanged)
      {
        _findUser.Email = model.Email;
        _findUser.EmailConfirmed = false;

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(_findUser);
        var request = HttpContext.Request;
        var baseUrl = $"{request.Scheme}://{request.Host}";
        var callbackUrl = $"{baseUrl}/Panel/Auth/ConfirmEmail?userId={_findUser.Id}&token={Uri.EscapeDataString(token)}";

        var emailRequest = new EmailRequestDto
        {
          To = _findUser.Email,
          Subject = "📧 Yeni E-Posta Adresi Doğrulama",
          Body = $@"
				<div style='font-family: Arial, sans-serif;'>
					<h2>E-Posta Güncelleme İşlemi</h2>
					<p>Merhaba {_findUser.FullName},</p>
					<p>Yeni e-posta adresinizi doğrulamak için aşağıdaki bağlantıya tıklayın:</p>
					<p style='font-size:18px; font-weight:bold;'>
						<a href='{callbackUrl}' style='text-decoration:none; color:#007bff;'>🔗 E-Postayı Doğrula</a>
					</p>
					<br/>
					<p style='color:red;'>⚠️ Bu bağlantı 15 dakika boyunca geçerlidir.</p>
				</div>"
        };

        await _emailService.SendAsync(emailRequest);
      }
      var result = await _userManager.UpdateAsync(_findUser);
      if (result.Succeeded)
      {
        var successMessage = emailChanged ? "E-posta değiştirildi. Onaylama işlemi gerekmektedir."
          : "Kullanıcı bilgileri güncellendi.";
        return Json(new { success = true, message = successMessage });
      }
      return Json(new { success = false, message = "Güncelleme başarısız." });
    }
    [HttpPost]
    public async Task<IActionResult> UpdateUserRoles(Guid userId, List<string> roles)
    {
      var _findUser = await _userManager.FindByIdAsync(userId.ToString());
      if (_findUser == null)
      {
        return Json(new { success = false, message = "Kullanıcı bulunamadı." });
      }

      var userRoles = await _userManager.GetRolesAsync(_findUser);
      var resultRemove = await _userManager.RemoveFromRolesAsync(_findUser, userRoles);
      if (!resultRemove.Succeeded)
      {
        return Json(new { success = false, message = "Mevcut roller kaldırılamadı." });
      }

      var resultAdd = await _userManager.AddToRolesAsync(_findUser, roles);
      if (resultAdd.Succeeded)
      {
        return Json(new { success = true, message = "Kullanıcı rolleri güncellendi." });
      }
      return Json(new { success = false, message = "Roller güncellenirken hata oluştu." });
    }



    //burası stok siparişleri
    [HttpGet]
    public async Task<IActionResult> GetOrdersByUserId(Guid id)
    {
      var _findStore = await _UnitOfWork.Repository<Store>().Entities.FirstOrDefaultAsync(x => x.UserId == id.ToString());
      var _findOrders = _findStore != null ? await _UnitOfWork.Repository<Order>().Entities.Where(x => x.StoreId == _findStore.Id).ToListAsync() : new List<Order>();
      return View(_findOrders);
    }
    //burası mağaza siparişleri.    
    [HttpGet]
    public async Task<IActionResult> GetOrdersMarketByUserId(Guid id)
    {
      var _findOrdersMarkets = await _UnitOfWork.Repository<OrderMarket>().Entities.Where(x => x.AppUserId == id.ToString()).ToListAsync();
      return View(_findOrdersMarkets);
    }

    [HttpGet]
    public async Task<IActionResult> GetUserLogsByUserId(Guid id)
    {
      var _findUserLogs = await _UnitOfWork.Repository<UserLog>().Entities.Where(x => x.UserId == id.ToString()).ToListAsync();
      return View(_findUserLogs);
    }

    [HttpGet]
    public async Task<IActionResult> GetTicketsByUserId(Guid id)
    {
      var _findTickets = await _UnitOfWork.Repository<Ticket>().Entities.Where(x => x.UserId == id.ToString()).ToListAsync();
      return View(_findTickets);
    }

    [HttpGet]
    public async Task<IActionResult> GetNotificationsByUserId(Guid id)
    {
      var _findNotifis = await _UnitOfWork.Repository<Notification>().Entities.Include(x => x.OperationType).Where(x => x.AppUserId == id.ToString()).ToListAsync();
      return View(_findNotifis);
    }

    [HttpGet]
    public async Task<IActionResult> GetAddressesByUserId(Guid id)
    {
      var _findAddress = await _UnitOfWork.Repository<Address>().Entities.Where(x => x.AppUserId == id.ToString()).ToListAsync();
      return View(_findAddress);
    }


  }
}


//Ayarlar Kısmı (Kaldırıldı)
//[HttpGet]
//public IActionResult Settings()
//{
//    var webFilePath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
//    var apiFilePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System.WebAPI", "appsettings.json");
//    var emailTemplatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplate.html");
//    var model = new SettingsViewModel
//    {
//        WebJsonContent = System.IO.File.ReadAllText(webFilePath),
//        ApiJsonContent = System.IO.File.ReadAllText(apiFilePath),
//        EmailTemplateContent = System.IO.File.Exists(emailTemplatePath) ? System.IO.File.ReadAllText(emailTemplatePath) : ""
//    };
//    return View(model);
//}
//[HttpPost]
//public IActionResult SaveSettings(SettingsViewModel model)
//{
//    try
//    {
//        var webFilePath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
//        var apiFilePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System.WebAPI", "appsettings.json");
//        var emailTemplatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplate.html");

//        if (!string.IsNullOrEmpty(model.WebJsonContent))
//        {
//            JObject.Parse(model.WebJsonContent);
//            System.IO.File.WriteAllText(webFilePath, model.WebJsonContent);
//        }

//        if (!string.IsNullOrEmpty(model.ApiJsonContent))
//        {
//            JObject.Parse(model.ApiJsonContent);
//            System.IO.File.WriteAllText(apiFilePath, model.ApiJsonContent);
//        }

//        if (!string.IsNullOrEmpty(model.EmailTemplateContent))
//        {
//            System.IO.File.WriteAllText(emailTemplatePath, model.EmailTemplateContent);
//        }

//        TempData["SuccessMessage"] = Messages.Data_Saved_Successfully_TR;
//    }
//    catch (Exception ex)
//    {
//        TempData["ErrorMessage"] = $"Bir hata oluştu: {ex.Message}";
//    }

//    return RedirectToAction("Settings");
//}
//[HttpPost]
//public IActionResult SetFolderPermission([FromBody] PermissionRequestModel request)
//{
//    try
//    {
//        string folderPath = Path.Combine(_env.WebRootPath, request.Folder);

//        if (!Directory.Exists(folderPath))
//        {
//            Directory.CreateDirectory(folderPath);
//        }

//        AddFolderPermissions(folderPath, request.User, FileSystemRights.Modify);

//        return Json("İzinler başarıyla eklendi.");
//    }
//    catch (Exception ex)
//    {
//        return StatusCode(500, "Beklenmeyen bir hata oluştu: " + ex.Message);
//    }
//}
//[HttpPost]
//public IActionResult RemoveFolderPermission([FromBody] PermissionRequestModel request)
//{
//    try
//    {
//        string folderPath = Path.Combine(_env.WebRootPath, request.Folder);

//        if (!Directory.Exists(folderPath))
//        {
//            return NotFound("Belirtilen klasör bulunamadı.");
//        }

//        RemoveFolderPermissions(folderPath, request.User);

//        return Json("İzinler başarıyla kaldırıldı.");
//    }
//    catch (Exception ex)
//    {
//        return StatusCode(500, "Beklenmeyen bir hata oluştu: " + ex.Message);
//    }
//}
//public void AddFolderPermissions(string folderPath, string user, FileSystemRights rights)
//{
//    DirectoryInfo directoryInfo = new(folderPath);
//    DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();

//    FileSystemAccessRule accessRule = new(
//        user,
//        rights,
//        InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
//        PropagationFlags.None,
//        AccessControlType.Allow
//    );

//    directorySecurity.AddAccessRule(accessRule);
//    directoryInfo.SetAccessControl(directorySecurity);
//}
//public void RemoveFolderPermissions(string folderPath, string user)
//{
//    DirectoryInfo directoryInfo = new(folderPath);
//    DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();

//    FileSystemAccessRule accessRule = new(
//        user,
//        FileSystemRights.Modify,
//        InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
//        PropagationFlags.None,
//        AccessControlType.Allow
//    );

//    directorySecurity.RemoveAccessRuleSpecific(accessRule);
//    directoryInfo.SetAccessControl(directorySecurity);
//}
//[HttpPost]
//public IActionResult DeleteAllUserRoles()
//{
//    try
//    {
//        var superadmin = _userManager.GetUserAsync(User).Result?.Id;
//        var userRoles = _DbContext.UserRoles.Where(x => x.UserId != superadmin).ToList();
//        _DbContext.UserRoles.RemoveRange(userRoles);
//        _DbContext.SaveChanges();
//        return Json(new { success = true, message = Messages.All_User_Roles_Deleted });
//    }
//    catch (Exception ex)
//    {
//        return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
//    }
//}
//[HttpPost]
//public IActionResult DeactivateAllUsers()
//{
//    try
//    {
//        var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
//        var users = _DbContext.Users.Where(x => x.UserName != superadmin).ToList();
//        foreach (var user in users)
//        {
//            user.Status = false;
//        }
//        _DbContext.SaveChanges();
//        return Json(new { success = true, message = Messages.All_Users_DeActive });
//    }
//    catch (Exception ex)
//    {
//        return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
//    }
//}

