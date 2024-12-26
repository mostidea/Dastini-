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
        private readonly UserManager<AppUser> _UserManager;
        private readonly IWarehouseSalesReportService _salesReportService;

        public ReportController(UserManager<AppUser> userManager, IWarehouseSalesReportService salesReportService)
        {
            _UserManager = userManager;
            _salesReportService = salesReportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _UserManager.GetUserAsync(User);
            var userId = Guid.Parse(user.Id);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var result = await _salesReportService.GetWarehouseSalesReportAsync(userId, isAdmin);
            if (result.Succeeded)
            {
                return View(result.Data);
            }
            else
            {
                return View();
            }
        }

    }
}
