using Microsoft.AspNetCore.Mvc;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public TicketController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
