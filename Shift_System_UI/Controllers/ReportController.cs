using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class ReportController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IWarehouseSalesReportService _salesReportService;

        public ReportController(UserManager<AppUser> userManager, IWarehouseSalesReportService salesReportService)
        {
            _userManager = userManager;
            _salesReportService = salesReportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var isSuperAdmin = await IsUserSuperAdminAsync(user);
            var isAdmin = await IsUserAdminAsync(user);
            var result = await _salesReportService.GetWarehouseSalesReportAsync(Guid.Parse(user.Id), isAdmin);
            return result.Succeeded ? View(result.Data) : View();
        }

        private async Task<AppUser> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }
        private async Task<bool> IsUserAdminAsync(AppUser user)
        {
            return (await _userManager.GetRolesAsync(user)).Contains("Admin");
        }
        private async Task<bool> IsUserSuperAdminAsync(AppUser user)
        {
            return (await _userManager.GetRolesAsync(user)).Contains("SuperAdmin");
        }
    }
}
