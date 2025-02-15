using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public HomeController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var _result = _DbContext.Brands.ToList();
            return View(_result);
        }


    }
}
