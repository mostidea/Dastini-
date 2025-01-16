using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public StoreController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Index()
        {
            return View(await _DbContext.Stores.Include(x => x.AppUser).ToListAsync());
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AddWarehouse(StoreAddModel _warehouse)
        {
            var warehouse = new Store
            {
                UserId = _warehouse.UserId,
                Name = _warehouse.Name,
                Description = _warehouse.Description,
            };
            await _DbContext.Stores.AddAsync(warehouse);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Added_Success_TR });
        }






        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MyStoreInfo()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).Include(x => x.AppUser).FirstOrDefaultAsync();
            return View(_result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Subscriptions()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            var _findsubs = await _DbContext.ModuleOfStores.Where(x => x.StoreId == _result.Id).Include(x => x.ModulePackage).ToListAsync();
            return View(_findsubs);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}


//Not: İçindekiler
//Giriş yapan admine ait abonelikler ve mağaza bilgileri ve değişikiklik talepleri
