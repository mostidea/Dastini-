using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    [Authorize(Roles = "SuperAdmin,BrandAdmin")]
    public class BrandsController : Controller
    {
        private readonly ApplicationDbContext _DbContext;

        public BrandsController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _result = await _DbContext.Brands.ToListAsync();
            return View(_result);
        }



    }
}
