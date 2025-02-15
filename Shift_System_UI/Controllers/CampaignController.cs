using Microsoft.AspNetCore.Mvc;

namespace Shift_System_UI.Controllers
{
    public class CampaignController : Controller
    {

        public CampaignController()
        {

        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
