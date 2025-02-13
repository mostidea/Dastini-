using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _DbContext.ModulePackages.ToListAsync());
        }

    }
}
