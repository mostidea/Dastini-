using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Shift_System.Application.DTOs.Email;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;
using Shift_System_UI.Models;
using System.Security.AccessControl; // Messages sınıfını kullanmak için ekliyoruz

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ISmsService _SmsService;
        private readonly IWebHostEnvironment _env;
        public AdminController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext, IEmailService emailService,
    IConfiguration configuration, IWebHostEnvironment env, ISmsService smsService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _dbContext = dbContext;
            _emailService = emailService;
            _configuration = configuration;
            _env = env;
            _SmsService = smsService;
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Page()
        {
            var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
            // Kullanıcılar ve onların rollerini içeren bir model oluşturuyoruz
            var model = new RoleAssignmentViewModel
            {
                Users = _userManager.Users.Where(x => x.UserName != superadmin).ToList(),
                Roles = _roleManager.Roles.ToList(),
                UserRoles = new List<UserRolesViewModel>()
            };

            // Kullanıcıların rolleri için bir liste dolduruyoruz
            foreach (var user in model.Users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.UserRoles.Add(new UserRolesViewModel
                {
                    Username = user.UserName,
                    FullName = user.FullName,      // FullName burada alınıyor
                    Email = user.Email,            // Email burada alınıyor
                    PhoneNumber = user.PhoneNumber, // PhoneNumber burada alınıyor
                    Roles = roles.ToList()
                });
            }
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult Settings()
        {
            var webFilePath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            var apiFilePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System.WebAPI", "appsettings.json");
            var emailTemplatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplate.html");

            var model = new SettingsViewModel
            {
                WebJsonContent = System.IO.File.ReadAllText(webFilePath),
                ApiJsonContent = System.IO.File.ReadAllText(apiFilePath),
                EmailTemplateContent = System.IO.File.Exists(emailTemplatePath) ? System.IO.File.ReadAllText(emailTemplatePath) : ""
            };

            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public IActionResult SaveSettings(SettingsViewModel model)
        {
            try
            {
                var webFilePath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                var apiFilePath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System.WebAPI", "appsettings.json");
                var emailTemplatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EmailTemplate.html");

                if (!string.IsNullOrEmpty(model.WebJsonContent))
                {
                    JObject.Parse(model.WebJsonContent);
                    System.IO.File.WriteAllText(webFilePath, model.WebJsonContent);
                }

                if (!string.IsNullOrEmpty(model.ApiJsonContent))
                {
                    JObject.Parse(model.ApiJsonContent);
                    System.IO.File.WriteAllText(apiFilePath, model.ApiJsonContent);
                }

                if (!string.IsNullOrEmpty(model.EmailTemplateContent))
                {
                    System.IO.File.WriteAllText(emailTemplatePath, model.EmailTemplateContent);
                }

                TempData["SuccessMessage"] = Messages.Data_Saved_Successfully_TR;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Bir hata oluştu: {ex.Message}";
            }

            return RedirectToAction("Settings");
        }

        [HttpPost]
        public IActionResult SetFolderPermission([FromBody] PermissionRequest request)
        {
            try
            {
                string folderPath = Path.Combine(_env.WebRootPath, request.Folder);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                AddFolderPermissions(folderPath, request.User, FileSystemRights.Modify);

                return Json("İzinler başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Beklenmeyen bir hata oluştu: " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult RemoveFolderPermission([FromBody] PermissionRequest request)
        {
            try
            {
                string folderPath = Path.Combine(_env.WebRootPath, request.Folder);

                if (!Directory.Exists(folderPath))
                {
                    return NotFound("Belirtilen klasör bulunamadı.");
                }

                RemoveFolderPermissions(folderPath, request.User);

                return Json("İzinler başarıyla kaldırıldı.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Beklenmeyen bir hata oluştu: " + ex.Message);
            }
        }

        public void AddFolderPermissions(string folderPath, string user, FileSystemRights rights)
        {
            DirectoryInfo directoryInfo = new(folderPath);
            DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();

            FileSystemAccessRule accessRule = new(
                user,
                rights,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.None,
                AccessControlType.Allow
            );

            directorySecurity.AddAccessRule(accessRule);
            directoryInfo.SetAccessControl(directorySecurity);
        }

        public void RemoveFolderPermissions(string folderPath, string user)
        {
            DirectoryInfo directoryInfo = new(folderPath);
            DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();

            FileSystemAccessRule accessRule = new(
                user,
                FileSystemRights.Modify,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.None,
                AccessControlType.Allow
            );

            directorySecurity.RemoveAccessRuleSpecific(accessRule);
            directoryInfo.SetAccessControl(directorySecurity);
        }

        public class PermissionRequest
        {
            public string? User { get; set; }
            public string? Folder { get; set; }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public IActionResult DeleteAllUserRoles()
        {
            try
            {
                var superadmin = _userManager.GetUserAsync(User).Result?.Id;
                var userRoles = _dbContext.UserRoles.Where(x => x.UserId != superadmin).ToList();
                _dbContext.UserRoles.RemoveRange(userRoles);
                _dbContext.SaveChanges();

                return Json(new { success = true, message = Messages.All_User_Roles_Deleted });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public IActionResult DeactivateAllUsers()
        {
            try
            {
                var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
                var users = _dbContext.Users.Where(x => x.UserName != superadmin).ToList();
                foreach (var user in users)
                {
                    user.Status = false;
                }
                _dbContext.SaveChanges();

                return Json(new { success = true, message = Messages.All_Users_DeActive });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public JsonResult GetAdminUsers()
        {
            var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
            var adminUsers = _userManager.GetUsersInRoleAsync("Admin").Result
                .Select(u => new { u.Id, u.UserName }).Where(x => x.UserName != superadmin)
                .ToList();

            return Json(adminUsers);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public JsonResult GetUsersWithoutCreatedBy()
        {
            var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
            var users = _dbContext.Users
                .Where(u => u.CreatedBy == null && u.UserName != superadmin)
                .Select(u => new { u.Id, u.UserName })
                .ToList();

            return Json(users);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public JsonResult AssignAdminToUser(string adminUserId, string targetUserId)
        {
            try
            {
                var targetUser = _dbContext.Users.FirstOrDefault(u => u.Id == targetUserId);
                if (targetUser != null)
                {
                    targetUser.CreatedBy = Guid.Parse(adminUserId);
                    _dbContext.SaveChanges();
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
            // Roller veritabanından alınıyor
            var roles = _roleManager.Roles.ToList();
            if (roles == null || roles.Count == 0)
            {
                // Eğer rol yoksa uyarı mesajı 
                TempData["Message"] = Messages.Role_Not_Found_TR;
                return RedirectToAction("Page");
            }

            var isNormalAdmin = await _userManager.GetUserAsync(User);
            bool isUserInRole = await _userManager.IsInRoleAsync(isNormalAdmin, "SuperAdmin");
            ViewBag.IsSuperAdmin = isUserInRole;

            var model = new CreateUserViewModel
            {
                Roles = roles // Rolleri modele ekliyoruz
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            var superadmin = _userManager.GetUserAsync(User).Result?.UserName;
            var isNormalAdmin = _userManager.GetUserAsync(User).Result;
            var getCreatedByForAdmin = _userManager.GetUserAsync(User).Result.Id;
            bool normaladin = isNormalAdmin.UserName != superadmin;

            // Kullanıcı adı veya e-posta kontrolü
            var existingUserByUsername = await _userManager.FindByNameAsync(model.Username);
            var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);

            if (existingUserByUsername != null)
            {
                return Json(new { success = false, message = Messages.User_Already_Exists_TR });
            }

            if (existingUserByEmail != null)
            {
                return Json(new { success = false, message = Messages.Email_Already_Exists_TR });
            }

            // Yeni kullanıcı oluşturma
            var user = new AppUser
            {
                CreatedBy = normaladin ? Guid.Parse(getCreatedByForAdmin) : null,
                Status = true,
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.RoleName))
                {
                    var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
                    if (roleExists)
                    {
                        await _userManager.AddToRoleAsync(user, model.RoleName);
                        return Json(new { success = true, message = Messages.User_Created_Successfully_TR + Messages.Role_Assigned_Successfully_TR });
                    }
                    else
                    {
                        return Json(new { success = true, message = Messages.User_Created_Successfully_TR + Messages.Role_Not_Found_TR });
                    }
                }
                else
                {
                    return Json(new { success = true, message = Messages.User_Created_Successfully_TR });
                }
            }
            else
            {
                var errorMessages = string.Join(" ", result.Errors.Select(e => e.Description));
                return Json(new { success = false, message = "Kullanıcı kaydedilemedi: " + errorMessages });
            }
        }

        [Authorize(Roles = "SuperAdmin")]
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

        [Authorize(Roles = "SuperAdmin")]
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

        [Authorize(Roles = "SuperAdmin")]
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

        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(Guid id, bool status)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = Messages.User_Not_Found_TR });
            }

            user.Status = status;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = Messages.User_Update_Failed_TR });
            }
        }

        [HttpGet]
        public async Task<IActionResult> UserEditRoles(Guid id)
        {
            var getMe = await _userManager.GetUserAsync(User);
            var getRoles = await _userManager.GetRolesAsync(getMe);
            bool isSuperAdmin = getRoles.Contains("SuperAdmin");
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = Messages.User_Not_Found_TR });
            }
            var userRoles = await _userManager.GetRolesAsync(user);
            // allRoles değişkenini if-else bloğu dışında tanımlıyoruz
            List<IdentityRole> allRoles;
            if (!isSuperAdmin)
            {
                allRoles = _roleManager.Roles.Where(x => x.Name != "Admin" && x.Name != "SuperAdmin").ToList();
            }
            else
            {
                allRoles = _roleManager.Roles.ToList();
            }
            var _roles = allRoles.Select(role => new
            {
                roleName = role.Name,
                isSelected = userRoles.Contains(role.Name)
            }).ToList();
            return Json(new { userId = user.Id, roles = _roles });
        }

        [HttpPost]
        public async Task<IActionResult> UserEditRoles(UserRolesEditViewModelForWeb model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null)
            {
                return Json(new { success = false, message = Messages.User_Not_Found_TR });
            }

            if (model.Roles == null)
            {
                return Json(new { success = false, message = Messages.Invalid_Input_TR });
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();
            var rolesToAdd = selectedRoles.Except(userRoles).ToList();
            var rolesToRemove = userRoles.Except(selectedRoles).ToList();

            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

            if (addResult.Succeeded && removeResult.Succeeded)
            {
                return Json(new { success = true, message = Messages.Role_Assigned_Successfully_TR });
            }
            else
            {
                return Json(new { success = false, message = Messages.Role_Assignment_Failed_TR });
            }
        }

        [HttpGet]
        public async Task<IActionResult> UsersOfAdmin()
        {
            var userid = _userManager.GetUserAsync(User).Result?.Id;

            // Kullanıcılar ve onların rollerini içeren bir model oluşturuyoruz
            var model = new RoleAssignmentViewModel
            {
                Users = _userManager.Users.Where(x => x.CreatedBy == Guid.Parse(userid)).ToList(),
                Roles = _roleManager.Roles.ToList(),
                UserRoles = new List<UserRolesViewModel>()
            };

            // Kullanıcıların rolleri için bir liste dolduruyoruz
            foreach (var user in model.Users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.UserRoles.Add(new UserRolesViewModel
                {
                    Username = user.UserName,
                    FullName = user.FullName,      // FullName burada alınıyor
                    Email = user.Email,            // Email burada alınıyor
                    PhoneNumber = user.PhoneNumber, // PhoneNumber burada alınıyor
                    Roles = roles.ToList()
                });
            }
            return View(model);
        }

    }
}
