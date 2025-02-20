using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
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
        public async Task<IActionResult> Index()
        {
            var banners = await _DbContext.Banners.Include(x => x.Sliders).ToListAsync();
            var brands = await _DbContext.Brands.ToListAsync();
            var viewModel = new HomeViewModel
            {
                Banners = banners,
                Brands = brands
            };
            return View(viewModel);
        }

        public class HomeViewModel
        {
            public List<Banner> Banners { get; set; }
            public List<Brand> Brands { get; set; }
        }

    }
}
