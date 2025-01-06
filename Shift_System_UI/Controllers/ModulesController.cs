using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class ModulesController : Controller
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly ApplicationDbContext _DbContext;
        public ModulesController(ApplicationDbContext dbContext, UserManager<AppUser> userManager)
        {
            _DbContext = dbContext;
            _UserManager = userManager;
        }

        //       [HttpGet]
        //       public async Task<IActionResult> Index()
        //       {
        //           var superadmin = _UserManager.GetUserAsync(User).Result?.UserName;
        //           var modulelist = await _DbContext.ModulePackages.ToListAsync();
        //           ViewBag.AdminUsers = _UserManager.GetUsersInRoleAsync("Admin").Result
        //.Select(u => new { u.Id, u.UserName, u.FullName }).Where(x => x.UserName != superadmin).ToList();
        //           return View(modulelist);
        //       }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var superadmin = (await _UserManager.GetUserAsync(User))?.UserName;
            var modulelist = await _DbContext.ModulePackages.ToListAsync();
            var adminUsers = (await _UserManager.GetUsersInRoleAsync("Admin"))
                            .Where(u => u.UserName != superadmin)
                            .Select(u => new AppUser
                            {
                                Id = u.Id,
                                UserName = u.UserName,
                                FullName = u.FullName
                            })
                            .ToList();
            var model = new ModulesAndAdminUsersModel
            {
                ModulePackages = modulelist,
                AdminUsers = adminUsers
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddModule(AssignModuleDto moduleDto)
        {
            var _dto = new ModuleOfUser
            {
                UserId = moduleDto.UserId,
                ModulePackageId = moduleDto.ModuleId,
            };
            await _DbContext.AddAsync(_dto);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Added_Success_TR });
        }


        [HttpPost]
        public async Task<IActionResult> AddAssign(AssignModuleDto moduleDto)
        {
            var _data = new ModuleOfUser
            {
                UserId = moduleDto.UserId,
                ModulePackageId = moduleDto.ModuleId,
            };
            await _DbContext.AddAsync(_data);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Updated_Success_TR });
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAssign(Guid id)
        {
            var moduleOfUser = await _DbContext.ModuleOfUsers.FindAsync(id);
            _DbContext.ModuleOfUsers.Remove(moduleOfUser);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Deleted_Success_TR });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAssign(AssignModuleDto moduleDto)
        {
            var _data = await _DbContext.ModuleOfUsers.FindAsync(moduleDto.Id);
            _data.UserId = moduleDto.UserId;
            _data.ModulePackageId = _data.ModulePackageId;
            _DbContext.Update(_data);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Updated_Success_TR });
        }

    }
}
