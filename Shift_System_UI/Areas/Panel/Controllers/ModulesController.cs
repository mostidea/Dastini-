using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    [Authorize(Roles = "SuperAdmin")]
    public class ModulesController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public ModulesController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _result = await _DbContext.ModulePackages.ToListAsync();
            return View(_result);
        }

    }
}
