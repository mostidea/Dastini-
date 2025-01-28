using System.Linq.Dynamic.Core;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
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
            var moduleNames = await _DbContext.ModulePackages.Select(mp => mp.Name).ToListAsync();
            var stores = await _DbContext.Stores.Include(s => s.ModuleOfStores).ThenInclude(mos => mos.ModulePackage).ToListAsync();
            var storeViewModels = stores.Select(store => new StoreModuleViewModel
            {
                Id = store.Id,
                StoreName = store.Name,
                TaxOffice = store.TaxOffice,
                TaxNumber = store.TaxNumber,
                PostalCode = store.PostalCode,
                City = store.City.Name,
                PhoneNumber = store.PhoneNumber,
                ModuleStatuses = moduleNames.ToDictionary(
                    moduleName => moduleName,
                    moduleName => store.ModuleOfStores.Any(mos => mos.ModulePackage.Name == moduleName && mos.Status == true)
                )
            }).ToList();
            ViewBag.ModuleNames = moduleNames;
            return View(storeViewModels);
        }

        //mağazam bayi anasayfa
        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Dashboard()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var checkfirstLogin = await _DbContext.Users.Where(x => x.Id == _Userid && x.FirstLogin == true).FirstOrDefaultAsync();
            if (checkfirstLogin != null)
                return Redirect("/Home/Profile/");
            else
                return View();
        }


        //mağazam stoğumdaki ürünler
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MyProductsOfStore()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _data = await _DbContext.ProductStockOfStores.Include(x => x.Store).Include(x => x.Product)
                    .ThenInclude(x => x.ProductImages).Include(x => x.Product).ThenInclude(x => x.SubCategory).ToListAsync();
            var _result = _data.Where(x => x.Store.UserId == _Userid);
            return View(_result);
        }

        //mağazam bilgiler
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MyStoreInfo()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).Include(x => x.AppUser).FirstOrDefaultAsync();
            return View(_result);
        }

        //mağazam abonelik bilgileri
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Subscriptions()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            var _findsubs = await _DbContext.ModuleOfStores.Where(x => x.StoreId == _result.Id).Include(x => x.ModulePackage).ToListAsync();
            return View(_findsubs);
        }


    }
}

//Not: İçindekiler
//Giriş yapan admine ait abonelikler ve mağaza bilgileri ve değişikiklik talepleri
