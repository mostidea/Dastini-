using Microsoft.AspNetCore.Mvc;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {

        [HttpGet]
        public async Task<IActionResult> List()
        {
            return View();
        }

    }
}
