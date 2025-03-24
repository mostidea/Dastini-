using System.Security.Claims;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
  public class ReportsController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IUserLogSaveService _UserLogSaveService;


    public ReportsController(IUnitOfWork unitOfWork, IUserLogSaveService userLogSaveService)
    {
      _UnitOfWork = unitOfWork;
      _UserLogSaveService = userLogSaveService;
    }

    [HttpGet]
    public IActionResult Index()
    {
      return View();
    }

    //ana merkez stok siparişleri görülecek. Eğer admin ise tüm kayıtları, mağaza ise sadece kendi sipariş raporlarını görebilecek
    [HttpGet("Panel/Reports/Orders/{storeId?}")]
    public async Task<IActionResult> Orders(string searchQuery, string dateFilter, string statusFilter, string paymentFilter,
        int pageSize = 250, int page = 1, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<Order>().Entities.Include(o => o.OperationType).Include(o => o.Store).AsQueryable();

      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);
          if (!hasAccess)
            return Forbid();
          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }
      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      if (!string.IsNullOrEmpty(paymentFilter))
      {
        if (paymentFilter == "true")
        {
          query = query.Where(o => o.IsPaid == true);
        }
        else if (paymentFilter == "false")
        {
          query = query.Where(o => o.IsPaid == false || o.IsPaid == null);
        }
      }

      query = sortColumn switch
      {
        "OrderNumber" => sortOrder == "asc" ? query.OrderBy(o => o.OrderNumber) : query.OrderByDescending(o => o.OrderNumber),
        "TotalPrice" => sortOrder == "asc" ? query.OrderBy(o => o.TotalPrice) : query.OrderByDescending(o => o.TotalPrice),
        "OperationType.Name" => sortOrder == "asc" ? query.OrderBy(o => o.OperationType.Name) : query.OrderByDescending(o => o.OperationType.Name),
        _ => sortOrder == "asc" ? query.OrderBy(o => o.CreatedDate) : query.OrderByDescending(o => o.CreatedDate)
      };

      var totalItems = await query.CountAsync();
      var orders = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      ViewBag.SearchQuery = searchQuery;
      ViewBag.DateFilter = dateFilter;
      ViewBag.StatusFilter = statusFilter;
      ViewBag.PaymentFilter = paymentFilter;
      ViewBag.PageSize = pageSize;
      ViewBag.CurrentPage = page;
      ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
      ViewBag.SortColumn = sortColumn;
      ViewBag.SortOrder = sortOrder;

      return View(orders);
    }

    [HttpGet("Panel/Reports/ExportToPdf/{storeId?}")]
    public async Task<IActionResult> ExportToPdf(string searchQuery, string dateFilter, string statusFilter, string paymentFilter, Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<Order>().Entities
          .Include(o => o.OperationType)
          .Include(o => o.Store)
          .AsQueryable();

      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities
              .AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);

          if (!hasAccess)
            return Forbid();

          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }
      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      if (!string.IsNullOrEmpty(paymentFilter))
      {
        if (paymentFilter == "true")
        {
          query = query.Where(o => o.IsPaid == true);
        }
        else if (paymentFilter == "false")
        {
          query = query.Where(o => o.IsPaid == false || o.IsPaid == null);
        }
      }

      var orders = await query.ToListAsync();

      using var stream = new MemoryStream();
      var document = new Document(PageSize.A4);
      var writer = PdfWriter.GetInstance(document, stream);
      document.Open();

      var font = FontFactory.GetFont(FontFactory.HELVETICA, 12);
      var table = new PdfPTable(5) { WidthPercentage = 100 };

      table.AddCell(new PdfPCell(new Phrase("Sipariş No", font)));
      table.AddCell(new PdfPCell(new Phrase("Toplam Fiyat", font)));
      table.AddCell(new PdfPCell(new Phrase("Durum", font)));
      table.AddCell(new PdfPCell(new Phrase("Tarih", font)));
      table.AddCell(new PdfPCell(new Phrase("Ödeme", font)));

      foreach (var order in orders)
      {
        table.AddCell(order.OrderNumber);
        table.AddCell("₺" + order.TotalPrice.ToString("F2"));
        table.AddCell(order.OperationType?.Name ?? "Bilinmiyor");
        table.AddCell(order.CreatedDate?.ToString("dd.MM.yyyy") ?? "-");
        table.AddCell(order.IsPaid == true ? "Tamamlandı" : "Beklemede");
      }

      document.Add(table);
      document.Close();

      await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.CreateReportOperationTypeId));

      return File(stream.ToArray(), "application/pdf", "SiparisRaporu.pdf");
    }
    [HttpGet("Panel/Reports/ExportToExcel/{storeId?}")]
    public async Task<IActionResult> ExportToExcel(string searchQuery, string dateFilter, string statusFilter, string paymentFilter, Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<Order>().Entities
          .Include(o => o.OperationType)
          .Include(o => o.Store)
          .AsQueryable();


      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities
              .AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);

          if (!hasAccess)
            return Forbid();

          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }
      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      if (!string.IsNullOrEmpty(paymentFilter))
      {
        if (paymentFilter == "true")
        {
          query = query.Where(o => o.IsPaid == true);
        }
        else if (paymentFilter == "false")
        {
          query = query.Where(o => o.IsPaid == false || o.IsPaid == null);
        }
      }

      var orders = await query.ToListAsync();

      using var workbook = new XLWorkbook();
      var worksheet = workbook.Worksheets.Add("Siparişler");

      worksheet.Cell(1, 1).Value = "Sipariş No";
      worksheet.Cell(1, 2).Value = "Toplam Fiyat";
      worksheet.Cell(1, 3).Value = "Durum";
      worksheet.Cell(1, 4).Value = "Tarih";
      worksheet.Cell(1, 5).Value = "Ödeme";

      int row = 2;
      foreach (var order in orders)
      {
        worksheet.Cell(row, 1).Value = order.OrderNumber;
        worksheet.Cell(row, 2).Value = $"₺{order.TotalPrice:F2}";
        worksheet.Cell(row, 3).Value = order.OperationType?.Name ?? "Bilinmiyor";
        worksheet.Cell(row, 4).Value = order.CreatedDate?.ToString("dd.MM.yyyy") ?? "-";
        worksheet.Cell(row, 5).Value = order.IsPaid == true ? "Tamamlandı" : "Beklemede";
        row++;
      }

      using var stream = new MemoryStream();
      workbook.SaveAs(stream);
      await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.CreateReportOperationTypeId));

      return File(stream.ToArray(),
          "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
          "SiparisRaporu.xlsx");
    }
    /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// ///
    //mağaza e-ticaret siparişlerini görülecek. Eğer admin ise tüm kayıtları, mağaza ise sadece kendi sipariş raporlarını görebilecek.
    [HttpGet("Panel/Reports/OrdersMarket/{storeId?}")]
    public async Task<IActionResult> OrdersMarket(string searchQuery, string dateFilter, string statusFilter,
       int pageSize = 250, int page = 1, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<OrderMarket>().Entities
          .Include(o => o.OperationType)
          .Include(o => o.Store)
          .AsQueryable();

      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities
              .AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);

          if (!hasAccess)
            return Forbid();

          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }

      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      query = sortColumn switch
      {
        "OrderNumber" => sortOrder == "asc" ? query.OrderBy(o => o.OrderNumber) : query.OrderByDescending(o => o.OrderNumber),
        "TotalPrice" => sortOrder == "asc" ? query.OrderBy(o => o.TotalPrice) : query.OrderByDescending(o => o.TotalPrice),
        "OperationType.Name" => sortOrder == "asc" ? query.OrderBy(o => o.OperationType.Name) : query.OrderByDescending(o => o.OperationType.Name),
        _ => sortOrder == "asc" ? query.OrderBy(o => o.CreatedDate) : query.OrderByDescending(o => o.CreatedDate)
      };

      var totalItems = await query.CountAsync();
      var orders = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      ViewBag.SearchQuery = searchQuery;
      ViewBag.DateFilter = dateFilter;
      ViewBag.StatusFilter = statusFilter;
      ViewBag.PageSize = pageSize;
      ViewBag.CurrentPage = page;
      ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
      ViewBag.SortColumn = sortColumn;
      ViewBag.SortOrder = sortOrder;

      return View(orders);
    }

    [HttpGet("Panel/Reports/ExportToPdfMarket/{storeId?}")]
    public async Task<IActionResult> ExportToPdfMarket(string searchQuery, string dateFilter, string statusFilter, Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<OrderMarket>().Entities.Include(o => o.OperationType).Include(o => o.Store).AsQueryable();

      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);

          if (!hasAccess)
            return Forbid();

          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }

      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      var orders = await query.ToListAsync();

      using var stream = new MemoryStream();
      var document = new Document(PageSize.A4);
      var writer = PdfWriter.GetInstance(document, stream);
      document.Open();

      var font = FontFactory.GetFont(FontFactory.HELVETICA, 12);
      var table = new PdfPTable(5) { WidthPercentage = 100 };

      table.AddCell(new PdfPCell(new Phrase("Sipariş No", font)));
      table.AddCell(new PdfPCell(new Phrase("Toplam Fiyat", font)));
      table.AddCell(new PdfPCell(new Phrase("Durum", font)));
      table.AddCell(new PdfPCell(new Phrase("Tarih", font)));
      table.AddCell(new PdfPCell(new Phrase("Ödeme", font)));

      foreach (var order in orders)
      {
        table.AddCell(order.OrderNumber);
        table.AddCell("₺" + order.TotalPrice.ToString("F2"));
        table.AddCell(order.OperationType?.Name ?? "Bilinmiyor");
        table.AddCell(order.CreatedDate?.ToString("dd.MM.yyyy") ?? "-");
      }

      document.Add(table);
      document.Close();
      await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.CreateReportOperationTypeId));

      return File(stream.ToArray(), "application/pdf", "SiparisRaporu_Market.pdf");
    }

    [HttpGet("Panel/Reports/ExportToExcelMarket/{storeId?}")]
    public async Task<IActionResult> ExportToExcelMarket(string searchQuery, string dateFilter, string statusFilter, Guid? storeId = null)
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
      var query = _UnitOfWork.Repository<OrderMarket>().Entities
          .Include(o => o.OperationType)
          .Include(o => o.Store)
          .AsQueryable();

      if (!userRoles.Contains("SuperAdmin"))
      {
        if (storeId.HasValue)
        {
          var hasAccess = await _UnitOfWork.Repository<Store>().Entities
              .AnyAsync(s => s.Id == storeId.Value && s.UserId == userId);

          if (!hasAccess)
            return Forbid();

          query = query.Where(o => o.StoreId == storeId.Value);
        }
        else
        {
          query = query.Where(o => o.Store != null && o.Store.UserId == userId);
        }
      }
      else if (storeId.HasValue)
      {
        query = query.Where(o => o.StoreId == storeId.Value);
      }

      if (!string.IsNullOrEmpty(searchQuery))
      {
        query = query.Where(o => o.OrderNumber.Contains(searchQuery));
      }

      DateTime startDate = DateTime.MinValue;
      DateTime endDate = DateTime.MaxValue;
      switch (dateFilter)
      {
        case "daily":
          startDate = DateTime.Today;
          endDate = startDate.AddDays(1);
          break;
        case "weekly":
          startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
          endDate = startDate.AddDays(7);
          break;
        case "monthly":
          startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
          endDate = startDate.AddMonths(1);
          break;
        case "3months":
          startDate = DateTime.Today.AddMonths(-3);
          break;
      }

      query = query.Where(o => o.CreatedDate >= startDate && o.CreatedDate < endDate);

      if (!string.IsNullOrEmpty(statusFilter))
      {
        query = query.Where(o => o.OperationType.Name == statusFilter);
      }

      var orders = await query.ToListAsync();

      using var workbook = new XLWorkbook();
      var worksheet = workbook.Worksheets.Add("Siparişler");

      worksheet.Cell(1, 1).Value = "Sipariş No";
      worksheet.Cell(1, 2).Value = "Toplam Fiyat";
      worksheet.Cell(1, 3).Value = "Durum";
      worksheet.Cell(1, 4).Value = "Tarih";
      worksheet.Cell(1, 5).Value = "Ödeme";

      int row = 2;
      foreach (var order in orders)
      {
        worksheet.Cell(row, 1).Value = order.OrderNumber;
        worksheet.Cell(row, 2).Value = $"₺{order.TotalPrice:F2}";
        worksheet.Cell(row, 3).Value = order.OperationType?.Name ?? "Bilinmiyor";
        worksheet.Cell(row, 4).Value = order.CreatedDate?.ToString("dd.MM.yyyy") ?? "-";
        row++;
      }

      using var stream = new MemoryStream();
      workbook.SaveAs(stream);
      await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.CreateReportOperationTypeId));

      return File(stream.ToArray(),
          "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
          "SiparisRaporu_Market.xlsx");
    }

  }
}
