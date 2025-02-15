using Microsoft.AspNetCore.Mvc;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {
        public OrdersController()
        {

        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
