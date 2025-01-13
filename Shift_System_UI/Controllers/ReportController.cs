using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class ReportController : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View();
        }

    }
}
