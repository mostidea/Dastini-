using System.Linq.Dynamic.Core;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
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
    [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
    //Mağazalar ve mağazalara ait modüllerin görünümü
    public async Task<IActionResult> EditById(Guid id)
    {
      var _cities = await _DbContext.Cities.ToListAsync();
      ViewBag.CityList = _cities;
      var _result = await _DbContext.Stores.Include(x => x.City).Include(x => x.AppUser).Where(x => x.Id == id).FirstOrDefaultAsync();
      return View(_result);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,StoreAdmin")]
    public async Task<IActionResult> AssignModules(Guid id)
    {
      var store = await _DbContext.Stores.Include(x => x.City).Include(x => x.District).Include(x => x.AppUser).FirstOrDefaultAsync(x => x.Id == id);
      ViewBag.StoreId = store.Id;
      ViewBag.StoreName = store.Name;
      ViewBag.StoreCity = store.City.Name;
      ViewBag.StoreDistrict = store.District.Name;
      ViewBag.StoreTaxOffice = store.TaxOffice;
      ViewBag.StoreTaxNumber = store.TaxNumber;
      ViewBag.StorePhone = store.PhoneNumber;
      ViewBag.AuthorizedPerson = store.AppUser.FullName;
      ViewBag.AuthorizedPersonPhone = store.AppUser.PhoneNumber;
      var modules = await _DbContext.ModuleOfStores.Include(x => x.OperationType).Include(x => x.ModulePackage).Where(x => x.StoreId == id).ToListAsync();
      ViewBag.AvailableModules = await _DbContext.ModulePackages.Where(x => !modules.Select(m => m.ModulePackageId).Contains(x.Id)).ToListAsync();
      return View(modules);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,StoreAdmin")]
    public async Task<IActionResult> AssignModule(Guid storeId, Guid moduleId, string licenceKey, int duration)
    {
      var newModule = new ModuleOfStore
      {
        StoreId = storeId,
        ModulePackageId = moduleId,
        LicenceKey = Guid.NewGuid(),
        StartDate = DateTime.Now,
        OperationTypeId = Guid.Parse(StaticValueHelpers.ExtendModuleOperationTypeId),
        EndDate = DateTime.Now.AddDays(duration)
      };
      await _DbContext.ModuleOfStores.AddAsync(newModule);
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true, message = "Modül başarıyla atandı!" });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,StoreAdmin")]
    public async Task<IActionResult> ExtendModule(Guid moduleId, int duration)
    {
      var module = await _DbContext.ModuleOfStores.FindAsync(moduleId);
      if (module == null) return NotFound();
      module.EndDate = module.EndDate.AddDays(duration); // 🔹 Kullanıcının girdiği süre kadar uzat
      module.OperationTypeId = Guid.Parse(StaticValueHelpers.ExtendModuleOperationTypeId);
      module.UpdatedDate = DateTime.Now;
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true, message = $"Modül süresi {duration} gün uzatıldı." });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,StoreAdmin")]
    public async Task<IActionResult> StopModule(Guid moduleId)
    {
      var module = await _DbContext.ModuleOfStores.FindAsync(moduleId);
      if (module == null) return NotFound();

      module.EndDate = DateTime.Now;
      module.OperationTypeId = Guid.Parse(StaticValueHelpers.StopModuleOperationTypeId);
      module.UpdatedDate = DateTime.Now;
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true, message = "Modül devre dışı bırakıldı." });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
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


    [HttpPost]
    public IActionResult AddProductToStock()
    {
      return Json(true);
    }




    [HttpGet]
    [Authorize(Roles = "Dealer,SuperAdmin")]
    public async Task<IActionResult> MyProductsOfStore(Guid? id, int page = 1, string searchProductName = "", int pageSize = 250, string sortColumn = "ProductName", string sortOrder = "desc")
    {
      var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (!id.HasValue)
      {
        var store = await _DbContext.Stores.Where(s => s.UserId == _Userid).Select(s => s.Id).FirstOrDefaultAsync();
        id = store;
      }
      var query = _DbContext.ProductStockOfStores.Where(x => x.StoreId == id.Value).Include(x => x.Store)
   .Include(x => x.Product).ThenInclude(x => x.ProductImages).Include(x => x.Product).ThenInclude(x => x.SubCategory)
   .Include(x => x.Product).ThenInclude(x => x.ProductVariants).AsQueryable();

      // Arama: Ürün adı veya variant code üzerinden filtreleme
      if (!string.IsNullOrWhiteSpace(searchProductName))
      {
        query = query.Where(x =>
            x.Product.Name.Contains(searchProductName) ||
            x.Product.ProductVariants.Any(v => v.Code.Contains(searchProductName))
        );
      }

      // Sıralama: İstenen sütuna göre dinamik sıralama
      switch (sortColumn)
      {
        case "ProductName":
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Product.Name)
              : query.OrderByDescending(x => x.Product.Name);
          break;

        case "ProductCode":
          // İlgili ProductVariant'in Code değerine göre sıralama
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Code)
              : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Code);
          break;

        case "SubCategory":
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Product.SubCategory.Name)
              : query.OrderByDescending(x => x.Product.SubCategory.Name);
          break;

        case "Color":
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Color)
              : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Color);
          break;

        case "Size":
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Size)
              : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault(v => v.Id == x.ProductVariantId).Size);
          break;

        case "Stock":
          query = sortOrder == "asc"
              ? query.OrderBy(x => x.Quantity)
              : query.OrderByDescending(x => x.Quantity);
          break;

        default:
          // Varsayılan olarak ProductName'e göre sıralıyoruz
          query = sortOrder == "asc" ? query.OrderBy(x => x.Product.Name) : query.OrderByDescending(x => x.Product.Name);
          break;
      }

      // Toplam kayıt sayısı ve sayfa sayısı
      var totalItems = await query.CountAsync();
      var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

      // İstenen sayfa verisini alıyoruz
      var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      // ViewBag üzerinden sayfalama, arama ve sıralama bilgilerini view'a gönderiyoruz
      ViewBag.CurrentPage = page;
      ViewBag.TotalPages = totalPages;
      ViewBag.SearchProductName = searchProductName;
      ViewBag.PageSize = pageSize;
      ViewBag.SortColumn = sortColumn;
      ViewBag.SortOrder = sortOrder;

      return View(data);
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

  }
}

