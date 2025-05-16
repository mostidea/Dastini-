using System.Linq.Dynamic.Core;
using System.Security.Claims;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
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
    private readonly IProductStockService _ProductStockService;

    public StoreController(ApplicationDbContext dbContext, IProductStockService productStockService)
    {
      _DbContext = dbContext;
      _ProductStockService = productStockService;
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
      var _result = await _DbContext.Stores.Include(x => x.City).Include(x => x.District).Include(x => x.Neighbourhood).Include(x => x.AppUser).Where(x => x.Id == id).FirstOrDefaultAsync();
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

    [HttpGet]
    [Authorize(Roles = "Dealer,SuperAdmin")]
    public async Task<IActionResult> MyProductsOfStore(Guid? id, int page = 1, string searchProductName = "", int pageSize = 250, string sortColumn = "ProductName", string sortOrder = "desc")
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var result = await _ProductStockService.ProductsOfStoreAsync(id, userId, page, searchProductName, pageSize, sortColumn, sortOrder);
      ViewBag.Id = id; // 🔥 burası kritik
      ViewBag.CurrentPage = result.CurrentPage;
      ViewBag.TotalPages = result.TotalPages;
      ViewBag.SearchProductName = searchProductName;
      ViewBag.PageSize = pageSize;
      ViewBag.SortColumn = sortColumn;
      ViewBag.SortOrder = sortOrder;
      return View(result.Data);
    }

    [HttpGet("Panel/Reports/MyProductsOfStoreExport")]
    [Authorize(Roles = "Dealer,SuperAdmin")]
    public async Task<IActionResult> MyProductsOfStoreExport(string type, Guid? id, string searchProductName = "", string sortColumn = "ProductName", string sortOrder = "desc")
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var result = await _ProductStockService.ProductsOfStoreAsync(id, userId, 1, searchProductName, int.MaxValue, sortColumn, sortOrder);
      var data = result.Data;
      var storeName = data.FirstOrDefault()?.Store?.Name ?? "Mağaza";
      var today = DateTime.Now.ToString("dd.MM.yyyy");
      if (type == "pdf")
      {
        using var stream = new MemoryStream();
        var doc = new Document(PageSize.A4.Rotate(), 25, 25, 25, 25);
        PdfWriter.GetInstance(doc, stream);
        doc.Open();
        var fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13);
        var fontBody = FontFactory.GetFont(FontFactory.HELVETICA, 9);
        doc.Add(new Paragraph($"Magaza: {storeName}", fontTitle));
        doc.Add(new Paragraph($"Tarih: {today}", fontBody));
        doc.Add(new Paragraph(" "));
        var table = new PdfPTable(7) { WidthPercentage = 100 };
        table.AddCell(new Phrase("Ürün Adı", fontBody));
        table.AddCell(new Phrase("Varyant Kodu", fontBody));
        table.AddCell(new Phrase("Alt Kategori", fontBody));
        table.AddCell(new Phrase("Renk", fontBody));
        table.AddCell(new Phrase("Beden", fontBody));
        table.AddCell(new Phrase("Stok", fontBody));
        table.AddCell(new Phrase("Vitrin", fontBody));
        foreach (var item in data)
        {
          var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Id == item.ProductVariantId);
          var firstImage = item.Product.ProductImages.FirstOrDefault(x => x.Showcase == true);

          table.AddCell(item.Product.Name);
          table.AddCell(variant?.Code ?? "-");
          table.AddCell(item.Product.SubCategory?.Name ?? "-");
          table.AddCell(variant?.Color ?? "-");
          table.AddCell(variant?.Size ?? "-");
          table.AddCell(item.Quantity.ToString());
          table.AddCell(firstImage?.ImageUrl ?? "-");
        }
        doc.Add(table);
        doc.Close();
        return File(stream.ToArray(), "application/pdf", $"StokRaporu_{today.Replace(".", "")}.pdf");
      }
      if (type == "excel")
      {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Stok Raporu");
        sheet.Cell(1, 1).Value = $"Magaza: {storeName}";
        sheet.Cell(2, 1).Value = $"Tarih: {today}";
        sheet.Cell(4, 1).Value = "Ürün Adı";
        sheet.Cell(4, 2).Value = "Varyant Kodu";
        sheet.Cell(4, 3).Value = "Alt Kategori";
        sheet.Cell(4, 4).Value = "Renk";
        sheet.Cell(4, 5).Value = "Beden";
        sheet.Cell(4, 6).Value = "Stok";
        sheet.Cell(4, 7).Value = "Vitrin Görseli";
        int row = 5;
        foreach (var item in data)
        {
          var variant = item.Product.ProductVariants.FirstOrDefault(v => v.Id == item.ProductVariantId);
          var firstImage = item.Product.ProductImages.FirstOrDefault(x => x.Showcase == true);
          sheet.Cell(row, 1).Value = item.Product.Name;
          sheet.Cell(row, 2).Value = variant?.Code ?? "-";
          sheet.Cell(row, 3).Value = item.Product.SubCategory?.Name ?? "-";
          sheet.Cell(row, 4).Value = variant?.Color ?? "-";
          sheet.Cell(row, 5).Value = variant?.Size ?? "-";
          sheet.Cell(row, 6).Value = item.Quantity;
          sheet.Cell(row, 7).Value = firstImage?.ImageUrl ?? "-";
          row++;
        }
        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"StokRaporu_{today.Replace(".", "")}.xlsx");
      }
      return BadRequest("Geçersiz çıktı türü");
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
