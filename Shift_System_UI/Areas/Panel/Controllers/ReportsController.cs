using System.Security.Claims;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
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

        [HttpGet("Panel/Reports/Orders/{storeId?}")]
        public async Task<IActionResult> Orders(string searchQuery, string dateFilter, string statusFilter, string paymentFilter, int pageSize = 250, int page = 1, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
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
            var orders = await query.Select(o => new OrderListDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                TotalPrice = o.TotalPrice,
                CreatedDate = o.CreatedDate,
                IsPaid = o.IsPaid,
                StoreName = o.Store.Name,
                OperationTypeName = o.OperationType.Name
            }).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.SearchQuery = searchQuery;
            ViewBag.DateFilter = dateFilter;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.PaymentFilter = paymentFilter;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.StoreName = storeId.HasValue ? (await _UnitOfWork.Repository<Store>().GetByIdAsync(storeId.Value)).Name : null;
            return View(orders);
        }
        public class OrderListDto
        {
            public Guid Id { get; set; }
            public string OrderNumber { get; set; }
            public decimal TotalPrice { get; set; }
            public DateTime? CreatedDate { get; set; }
            public bool? IsPaid { get; set; }
            public string StoreName { get; set; }
            public string OperationTypeName { get; set; }
        }

        [HttpGet("Panel/Reports/ExportToPdf/{storeId?}")]
        public async Task<IActionResult> ExportToPdf(string searchQuery, string dateFilter, string statusFilter, string paymentFilter, Guid? storeId = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();
            var query = _UnitOfWork.Repository<Order>().Entities.Include(o => o.OperationType).Include(o => o.Store).AsQueryable();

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
            var query = _UnitOfWork.Repository<Order>().Entities.Include(o => o.OperationType).Include(o => o.Store).AsQueryable();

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
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SiparisRaporu.xlsx");
        }
        /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// ///
        [HttpGet("Panel/Reports/OrdersMarket/{storeId?}")]
        public async Task<IActionResult> OrdersMarket(string searchQuery, string dateFilter, string statusFilter, int pageSize = 250, int page = 1, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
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
            query = sortColumn switch
            {
                "OrderNumber" => sortOrder == "asc" ? query.OrderBy(o => o.OrderNumber) : query.OrderByDescending(o => o.OrderNumber),
                "TotalPrice" => sortOrder == "asc" ? query.OrderBy(o => o.TotalPrice) : query.OrderByDescending(o => o.TotalPrice),
                "OperationType.Name" => sortOrder == "asc" ? query.OrderBy(o => o.OperationType.Name) : query.OrderByDescending(o => o.OperationType.Name),
                "Store.Name" => sortOrder == "asc" ? query.OrderBy(o => o.Store.Name) : query.OrderByDescending(o => o.Store.Name),
                _ => sortOrder == "asc" ? query.OrderBy(o => o.CreatedDate) : query.OrderByDescending(o => o.CreatedDate)
            };
            var totalItems = await query.CountAsync();
            var orders = await query.Select(o => new OrderMarketListDto
            { Id = o.Id, OrderNumber = o.OrderNumber, StoreName = o.Store != null ? o.Store.Name : null, TotalPrice = o.TotalPrice, OperationTypeName = o.OperationType.Name, Shipped = o.Shipped, CreatedDate = o.CreatedDate })
    .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.SearchQuery = searchQuery;
            ViewBag.DateFilter = dateFilter;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.StoreName = storeId.HasValue ? (await _UnitOfWork.Repository<Store>().GetByIdAsync(storeId.Value)).Name : null;
            return View(orders);
        }
        public class OrderMarketListDto
        {
            public Guid Id { get; set; }
            public string OrderNumber { get; set; }
            public string StoreName { get; set; }
            public decimal TotalPrice { get; set; }
            public string OperationTypeName { get; set; }
            public bool? Shipped { get; set; }
            public DateTime? CreatedDate { get; set; }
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
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SiparisRaporu_Market.xlsx");
        }
        /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// /// ///

        [HttpGet("Panel/Reports/SalesSummary/{storeId?}")]
        public async Task<IActionResult> SalesSummary(string dateFilter, string searchQuery, string statusFilter, int pageSize = 100, int page = 1, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            var query = _UnitOfWork.Repository<OrderMarket>().Entities.Include(o => o.Store).Include(o => o.OrderDetailMarkets).Include(o => o.OperationType).Where(o => o.CreatedDate.HasValue).AsQueryable();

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
                query = query.Where(o => o.OrderNumber.Contains(searchQuery));

            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(o => o.OperationType.Name == statusFilter);

            DateTime startDate = DateTime.Today.AddYears(-1);
            if (dateFilter == "thisyear")
                startDate = new DateTime(DateTime.Today.Year, 1, 1);

            query = query.Where(o => o.CreatedDate >= startDate);

            Guid orderCompleted = new Guid(StaticValueHelpers.OrderCompletedOperationTypeId);
            Guid orderReturned = new Guid(StaticValueHelpers.OrderReturnOperationTypeId);

            var grouped = await query.GroupBy(o => new { o.CreatedDate.Value.Year, o.CreatedDate.Value.Month })
             .Select(g => new SalesSummaryViewModel
             {
                 Year = g.Key.Year,
                 Month = g.Key.Month,
                 TotalOrders = g.Count(),
                 TotalRevenue = g.Sum(x => x.TotalPrice),
                 TotalProductCount = g.SelectMany(x => x.OrderDetailMarkets).Sum(x => x.Quantity),
                 RefundAmount = g.Where(x => x.OperationTypeId == orderReturned).Sum(x => x.TotalPrice),
                 CompletedAmount = g.Where(x => x.OperationTypeId == orderCompleted).Sum(x => x.TotalPrice),
                 Profit = g.Where(x => x.OperationTypeId == orderCompleted).Sum(x => x.TotalPrice) -
                   g.Where(x => x.OperationTypeId == orderReturned).Sum(x => x.TotalPrice),
                 CompletedOrderCount = g.Count(x => x.OperationTypeId == orderCompleted),
                 RefundedOrderCount = g.Count(x => x.OperationTypeId == orderReturned),
                 OtherOrderCount = g.Count(x => x.OperationTypeId != orderCompleted && x.OperationTypeId != orderReturned)
             }).ToListAsync();
            grouped = sortColumn switch
            {
                "MonthName" => sortOrder == "asc" ? grouped.OrderBy(g => g.Month).ToList() : grouped.OrderByDescending(g => g.Month).ToList(),
                "TotalOrders" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalOrders).ToList() : grouped.OrderByDescending(g => g.TotalOrders).ToList(),
                "TotalProductCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalProductCount).ToList() : grouped.OrderByDescending(g => g.TotalProductCount).ToList(),
                "TotalRevenue" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalRevenue).ToList() : grouped.OrderByDescending(g => g.TotalRevenue).ToList(),
                "CompletedAmount" => sortOrder == "asc" ? grouped.OrderBy(g => g.CompletedAmount).ToList() : grouped.OrderByDescending(g => g.CompletedAmount).ToList(),
                "RefundAmount" => sortOrder == "asc" ? grouped.OrderBy(g => g.RefundAmount).ToList() : grouped.OrderByDescending(g => g.RefundAmount).ToList(),
                "Profit" => sortOrder == "asc" ? grouped.OrderBy(g => g.Profit).ToList() : grouped.OrderByDescending(g => g.Profit).ToList(),
                "CompletedOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.CompletedOrderCount).ToList() : grouped.OrderByDescending(g => g.CompletedOrderCount).ToList(),
                "RefundedOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.RefundedOrderCount).ToList() : grouped.OrderByDescending(g => g.RefundedOrderCount).ToList(),
                "OtherOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.OtherOrderCount).ToList() : grouped.OrderByDescending(g => g.OtherOrderCount).ToList(),
                _ => grouped.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).ToList()
            };
            var totalItems = grouped.Count;
            var pagedData = grouped.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.DateFilter = dateFilter;
            ViewBag.SearchQuery = searchQuery;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.PageSize = pageSize;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.StoreName = storeId.HasValue ? (await _UnitOfWork.Repository<Store>().GetByIdAsync(storeId.Value)).Name : null;
            return View(pagedData);
        }

        [HttpGet("Panel/Reports/SalesSummaryExport/{type}/{storeId?}")]
        public async Task<IActionResult> SalesSummaryExport(string type, string dateFilter, string searchQuery, string statusFilter, string sortColumn = "CreatedDate", string sortOrder = "desc", Guid? storeId = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            var query = _UnitOfWork.Repository<OrderMarket>().Entities
                .Include(o => o.Store)
                .Include(o => o.OrderDetailMarkets)
                .Include(o => o.OperationType)
                .Where(o => o.CreatedDate.HasValue)
                .AsQueryable();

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
                query = query.Where(o => o.OrderNumber.Contains(searchQuery));
            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(o => o.OperationType.Name == statusFilter);

            DateTime startDate = DateTime.Today.AddYears(-1);
            if (dateFilter == "thisyear")
                startDate = new DateTime(DateTime.Today.Year, 1, 1);

            query = query.Where(o => o.CreatedDate >= startDate);

            Guid orderCompleted = new Guid(StaticValueHelpers.OrderCompletedOperationTypeId);
            Guid orderReturned = new Guid(StaticValueHelpers.OrderReturnOperationTypeId);

            // 📌 Mağaza adı ve tarih aralığı bilgileri
            string storeName = "Tüm Mağazalar";
            if (storeId.HasValue)
            {
                storeName = await _UnitOfWork.Repository<Store>().Entities
                    .Where(s => s.Id == storeId.Value)
                    .Select(s => s.Name)
                    .FirstOrDefaultAsync() ?? "Bilinmeyen Mağaza";
            }

            string tarihAraligi = dateFilter == "thisyear"
                ? $"01.01.{DateTime.Today.Year} - {DateTime.Today:dd.MM.yyyy}"
                : $"{DateTime.Today.AddYears(-1):dd.MM.yyyy} - {DateTime.Today:dd.MM.yyyy}";

            var grouped = await query
                .GroupBy(o => new { o.CreatedDate.Value.Year, o.CreatedDate.Value.Month })
                .Select(g => new SalesSummaryViewModel
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalOrders = g.Count(),
                    TotalRevenue = g.Sum(x => x.TotalPrice),
                    TotalProductCount = g.SelectMany(x => x.OrderDetailMarkets).Sum(x => x.Quantity),
                    RefundAmount = g.Where(x => x.OperationTypeId == orderReturned).Sum(x => x.TotalPrice),
                    CompletedAmount = g.Where(x => x.OperationTypeId == orderCompleted).Sum(x => x.TotalPrice),
                    Profit = g.Where(x => x.OperationTypeId == orderCompleted).Sum(x => x.TotalPrice)
                            - g.Where(x => x.OperationTypeId == orderReturned).Sum(x => x.TotalPrice),
                    CompletedOrderCount = g.Count(x => x.OperationTypeId == orderCompleted),
                    RefundedOrderCount = g.Count(x => x.OperationTypeId == orderReturned),
                    OtherOrderCount = g.Count(x => x.OperationTypeId != orderCompleted && x.OperationTypeId != orderReturned)
                }).ToListAsync();

            grouped = sortColumn switch
            {
                "MonthName" => sortOrder == "asc" ? grouped.OrderBy(g => g.Month).ToList() : grouped.OrderByDescending(g => g.Month).ToList(),
                "TotalOrders" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalOrders).ToList() : grouped.OrderByDescending(g => g.TotalOrders).ToList(),
                "TotalProductCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalProductCount).ToList() : grouped.OrderByDescending(g => g.TotalProductCount).ToList(),
                "TotalRevenue" => sortOrder == "asc" ? grouped.OrderBy(g => g.TotalRevenue).ToList() : grouped.OrderByDescending(g => g.TotalRevenue).ToList(),
                "CompletedAmount" => sortOrder == "asc" ? grouped.OrderBy(g => g.CompletedAmount).ToList() : grouped.OrderByDescending(g => g.CompletedAmount).ToList(),
                "RefundAmount" => sortOrder == "asc" ? grouped.OrderBy(g => g.RefundAmount).ToList() : grouped.OrderByDescending(g => g.RefundAmount).ToList(),
                "Profit" => sortOrder == "asc" ? grouped.OrderBy(g => g.Profit).ToList() : grouped.OrderByDescending(g => g.Profit).ToList(),
                "CompletedOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.CompletedOrderCount).ToList() : grouped.OrderByDescending(g => g.CompletedOrderCount).ToList(),
                "RefundedOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.RefundedOrderCount).ToList() : grouped.OrderByDescending(g => g.RefundedOrderCount).ToList(),
                "OtherOrderCount" => sortOrder == "asc" ? grouped.OrderBy(g => g.OtherOrderCount).ToList() : grouped.OrderByDescending(g => g.OtherOrderCount).ToList(),
                _ => grouped.OrderByDescending(g => g.Year).ThenByDescending(g => g.Month).ToList()
            };

            if (type.ToLower() == "pdf")
            {
                using var stream = new MemoryStream();
                var document = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
                PdfWriter.GetInstance(document, stream);
                document.Open();

                var font = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                // 🧾 Mağaza ve tarih bilgisi
                document.Add(new Paragraph($"Mağaza: {storeName}", font));
                document.Add(new Paragraph($"Tarih Aralığı: {tarihAraligi}", font));
                document.Add(new Paragraph(" ", font)); // boşluk satırı

                var table = new PdfPTable(10) { WidthPercentage = 100 };
                table.AddCell(new Phrase("Ay", font));
                table.AddCell(new Phrase("Toplam Sipariş", font));
                table.AddCell(new Phrase("Toplam Ürün Sayısı", font));
                table.AddCell(new Phrase("Toplam Tutar (₺)", font));
                table.AddCell(new Phrase("Tamamlanan (₺)", font));
                table.AddCell(new Phrase("İade (₺)", font));
                table.AddCell(new Phrase("Toplam Kar (₺)", font));
                table.AddCell(new Phrase("Tamamlanan Adet", font));
                table.AddCell(new Phrase("İade Adet", font));
                table.AddCell(new Phrase("Diğer Adet", font));

                foreach (var item in grouped)
                {
                    table.AddCell(item.MonthName);
                    table.AddCell(item.TotalOrders.ToString());
                    table.AddCell(item.TotalProductCount.ToString());
                    table.AddCell(item.TotalRevenue.ToString("N2"));
                    table.AddCell(item.CompletedAmount.ToString("N2"));
                    table.AddCell(item.RefundAmount.ToString("N2"));
                    table.AddCell(item.Profit.ToString("N2"));
                    table.AddCell(item.CompletedOrderCount.ToString());
                    table.AddCell(item.RefundedOrderCount.ToString());
                    table.AddCell(item.OtherOrderCount.ToString());
                }

                document.Add(table);
                document.Close();
                return File(stream.ToArray(), "application/pdf", "KarZararRaporu.pdf");
            }
            else if (type.ToLower() == "excel")
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Kar-Zarar Raporu");

                // 🧾 Mağaza ve tarih bilgisi
                worksheet.Cell(1, 1).Value = $"Mağaza: {storeName}";
                worksheet.Cell(2, 1).Value = $"Tarih Aralığı: {tarihAraligi}";

                worksheet.Cell(4, 1).Value = "Ay";
                worksheet.Cell(4, 2).Value = "Toplam Sipariş";
                worksheet.Cell(4, 3).Value = "Toplam Ürün Sayısı";
                worksheet.Cell(4, 4).Value = "Toplam Tutar (₺)";
                worksheet.Cell(4, 5).Value = "Tamamlanan (₺)";
                worksheet.Cell(4, 6).Value = "İade (₺)";
                worksheet.Cell(4, 7).Value = "Toplam Kar (₺)";
                worksheet.Cell(4, 8).Value = "Tamamlanan Sayısı";
                worksheet.Cell(4, 9).Value = "İade Sayısı";
                worksheet.Cell(4, 10).Value = "Diğer Sayısı";

                int row = 5;
                foreach (var item in grouped)
                {
                    worksheet.Cell(row, 1).Value = item.MonthName;
                    worksheet.Cell(row, 2).Value = item.TotalOrders;
                    worksheet.Cell(row, 3).Value = item.TotalProductCount;
                    worksheet.Cell(row, 4).Value = item.TotalRevenue;
                    worksheet.Cell(row, 5).Value = item.CompletedAmount;
                    worksheet.Cell(row, 6).Value = item.RefundAmount;
                    worksheet.Cell(row, 7).Value = item.Profit;
                    worksheet.Cell(row, 8).Value = item.CompletedOrderCount;
                    worksheet.Cell(row, 9).Value = item.RefundedOrderCount;
                    worksheet.Cell(row, 10).Value = item.OtherOrderCount;
                    row++;
                }

                worksheet.Columns().AdjustToContents();
                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "KarZararRaporu.xlsx");
            }

            return BadRequest("Geçersiz format türü");
        }

    }
}
