using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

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
        //Mağazalar ve mağazalara ait modüllerin görünümü 
        public async Task<IActionResult> Index()
        {
            var moduleNames = await _DbContext.ModulePackages
                .Select(mp => mp.Name)
                .ToListAsync();
            var stores = await _DbContext.Stores
    .Include(s => s.ModuleOfStores)
    .ThenInclude(mos => mos.ModulePackage)
    .ToListAsync();
            var storeViewModels = stores.Select(store => new StoreModuleViewModel
            {
                StoreName = store.Name,
                TaxOffice = store.TaxOffice,
                TaxNumber = store.TaxNumber,
                ModuleStatuses = moduleNames.ToDictionary(
                    moduleName => moduleName,
                    moduleName => store.ModuleOfStores.Any(mos => mos.ModulePackage.Name == moduleName && mos.Status == true)
                )
            }).ToList();
            ViewBag.ModuleNames = moduleNames;
            return View(storeViewModels);
        }

        public class StoreModuleViewModel
        {
            public string? StoreName { get; set; }
            public string? TaxOffice { get; set; }
            public string? TaxNumber { get; set; }
            public Dictionary<string, bool>? ModuleStatuses { get; set; } // Modül Adı ve Durumu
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
