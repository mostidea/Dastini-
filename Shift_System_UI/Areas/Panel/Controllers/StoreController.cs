using System.Linq.Dynamic.Core;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public StoreController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        //Mağazalar ve mağazalara ait modüllerin görünümü
        public async Task<IActionResult> Index()
        {
            var stores = await _DbContext.Stores.Include(x => x.AppUser).Include(x => x.City).ToListAsync();
            return View(stores);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        //Mağazalar ve mağazalara ait modüllerin görünümü
        public async Task<IActionResult> EditById(Guid id)
        {
            var _cities = await _DbContext.Cities.ToListAsync();
            ViewBag.CityList = _cities;
            var _result = await _DbContext.Stores.Include(x => x.City).Include(x => x.AppUser).Where(x => x.Id == id).FirstOrDefaultAsync();
            return View(_result);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        public async Task<IActionResult> UpdateStore([FromBody] UpdateStoreDto model)
        {
            if (model == null || model.Id == Guid.Empty)
            {
                return BadRequest(new { succeeded = false, message = "Geçersiz mağaza bilgileri." });
            }
            var store = await _DbContext.Stores.FirstOrDefaultAsync(x => x.Id == model.Id);
            store.Name = model.Name;
            store.PostalCode = model.PostalCode;
            store.TaxNumber = model.TaxNumber;
            store.TaxOffice = model.TaxOffice;
            store.PhoneNumber = model.PhoneNumber;
            _DbContext.Stores.Update(store);
            await _DbContext.SaveChangesAsync();
            return Ok(new { succeeded = true, message = Messages.Updated_Success_TR });
        }










        //mağazam bayi anasayfa
        [HttpGet]
        [Authorize(Roles = "Dealer")]
        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Dealer")]
        public async Task<IActionResult> MyProductsOfStore()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var _data = await _DbContext.ProductStockOfStores
                .Where(x => x.Store.UserId == _Userid) // ✅ Doğrudan DB'de filtreleme yap
                .Include(x => x.Store)
                .Include(x => x.Product)
                    .ThenInclude(x => x.ProductImages)
                .Include(x => x.Product)
                    .ThenInclude(x => x.SubCategory)
                .Include(x => x.Product)
                    .ThenInclude(x => x.ProductVariants)
                .ToListAsync();

            return View(_data);
        }

        //mağazam abonelik bilgileri
        [HttpGet]
        [Authorize(Roles = "Dealer")]
        public async Task<IActionResult> Subscriptions()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            var _findsubs = await _DbContext.ModuleOfStores.Where(x => x.StoreId == _result.Id).Include(x => x.OperationType).Include(x => x.ModulePackage).ToListAsync();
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
