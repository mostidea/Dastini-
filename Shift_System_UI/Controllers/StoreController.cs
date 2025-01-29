using System.Linq.Dynamic.Core;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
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
        //Mağazalar ve mağazalara ait modüllerin görünümü
        public async Task<IActionResult> Index()
        {
            var moduleNames = await _DbContext.ModulePackages.Select(mp => mp.Name).ToListAsync();
            var stores = await _DbContext.Stores.Include(x => x.City).Include(s => s.ModuleOfStores).ThenInclude(mos => mos.ModulePackage).ToListAsync();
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
        [Authorize(Roles = "Admin")]
        public IActionResult Dashboard()
        {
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

        //mağazam abonelik bilgileri
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Subscriptions()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            var _findsubs = await _DbContext.ModuleOfStores.Where(x => x.StoreId == _result.Id).Include(x=>x.OperationType).Include(x => x.ModulePackage).ToListAsync();
            return View(_findsubs);
        }

        [HttpPost]
        public async Task<IActionResult> StorePostalCodeUpdate(string postalcode)
        {
            if (string.IsNullOrWhiteSpace(postalcode))
            {
                return Json(new { success = false, message = Messages.Invalid_Input_TR });
            }
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _find = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _Userid);
            if (_find == null)
            {
                return Json(new { success = false, message = "Kullanıcıya ait mağaza bulunamadı!" });
            }
            _find.PostalCode = postalcode;
            _DbContext.Update(_find);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Updated_Success_TR });
        }


    }
}

//Not: İçindekiler
//Giriş yapan admine ait abonelikler ve mağaza bilgileri ve değişikiklik talepleri
