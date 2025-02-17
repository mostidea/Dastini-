using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    [Authorize(Roles = "SuperAdmin,BrandAdmin")]
    public class BrandsController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        private readonly IBrandService _BrandService;

        public BrandsController(ApplicationDbContext dbContext, IBrandService brandService)
        {
            _DbContext = dbContext;
            _BrandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _result = await _DbContext.Brands.ToListAsync();
            return View(_result);
        }

        [HttpPost]
        public async Task<IActionResult> AddBrand(IFormFile LogoFile, string Name)
        {
            var isSuccess = await _BrandService.AddBrandAsync(LogoFile, Name);
            return Ok(new { success = true, message = Messages.Added_Success_TR });
        }

    }
}
