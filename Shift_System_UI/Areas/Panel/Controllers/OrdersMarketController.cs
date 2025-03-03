using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    public class OrdersMarketController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;

        public OrdersMarketController(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index(int page = 1, string searchOrderNumber = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");

            var ordersQuery = _UnitOfWork.Repository<OrderMarket>().Entities
                .Include(x => x.OperationType)
                .Include(x => x.Address).ThenInclude(a => a.City)
                .Include(x => x.Address).ThenInclude(a => a.District)
                .Include(x => x.Address).ThenInclude(a => a.Neighbourhood)
                .Include(x => x.City)
                .Include(x => x.District)
                .Include(x => x.Neighbourhood)
                .Include(x => x.OrderDetailMarkets).ThenInclude(x => x.Product)
                .AsQueryable();

            if (!isSuperAdmin)
            {
                var _findStore = _UnitOfWork.Repository<Store>().Entities.FirstOrDefault(x => x.UserId == _UserId);
                if (_findStore != null)
                {
                    ordersQuery = ordersQuery.Where(x => x.StoreId == _findStore.Id);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchOrderNumber))
            {
                ordersQuery = ordersQuery.Where(x => x.OrderNumber.Contains(searchOrderNumber));
            }

            List<string> validColumns = new List<string> { "OrderNumber", "CreatedDate" };
            if (!validColumns.Contains(sortColumn))
            {
                sortColumn = "CreatedDate";
            }

            ordersQuery = sortOrder == "asc"
                ? ordersQuery.OrderBy(x => EF.Property<object>(x, sortColumn))
                : ordersQuery.OrderByDescending(x => EF.Property<object>(x, sortColumn));

            // 📌 **Önce toplam kayıt sayısını al**
            int totalItems = ordersQuery.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // 📌 **Hatalı `page` değerlerini düzelt**
            if (page < 1) page = 1; // Negatif veya 0 olmamalı
            if (totalPages == 0) totalPages = 1; // Eğer hiç kayıt yoksa sayfa en az 1 olmalı
            if (page > totalPages) page = totalPages; // Sayfa sayısını aşmasını önle

            var orders = ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchOrderNumber = searchOrderNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).ToListAsync();
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            Guid? userStoreId = null;
            if (!isSuperAdmin)
            {
                var userStore = await _UnitOfWork.Repository<Store>().Entities
                    .Where(s => s.UserId == userId)
                    .Select(s => s.Id)
                    .FirstOrDefaultAsync();
                if (userStore == Guid.Empty)
                {
                    return new EmptyResult();
                }
                userStoreId = userStore;
            }
            var orderDetails = await _UnitOfWork.Repository<OrderDetailMarket>().Entities
      .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.City)
      .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.District)
      .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.Neighbourhood)
      .Include(x => x.OrderMarket).ThenInclude(x => x.City).Include(x => x.OrderMarket).ThenInclude(x => x.District)
      .Include(x => x.OrderMarket).ThenInclude(x => x.Neighbourhood).Include(x => x.Product).ThenInclude(x => x.ProductVariants)
      .Include(x => x.Product).ThenInclude(x => x.ProductImages).Include(x => x.OrderMarket).ThenInclude(x => x.AppUser)
      .Include(x => x.OrderMarket).ThenInclude(x => x.Store).Include(x => x.OrderMarket).ThenInclude(x => x.OperationType)
      .Where(x => x.OrderMarketId == id).ToListAsync();


            if (!orderDetails.Any())
            {
                return new EmptyResult(); // Hiçbir şey dönmüyor
            }
            var orderMarket = orderDetails.First().OrderMarket;
            // Eğer kullanıcı SuperAdmin değilse, siparişin StoreId'si ile karşılaştır
            if (!isSuperAdmin && orderMarket.StoreId != userStoreId)
            {
                return new EmptyResult(); // Hiçbir şey dönmüyor
            }
            var storeStockList = orderMarket.StoreId.HasValue
    ? await _UnitOfWork.Repository<ProductStockOfStore>().Entities
        .Where(x => x.StoreId == orderMarket.StoreId).ToListAsync()
    : new List<ProductStockOfStore>();
            var productVariantStockList = isSuperAdmin
    ? await _UnitOfWork.Repository<ProductVariant>().Entities
        .Where(x => orderDetails.Select(d => d.ProductVariantId).Distinct().Contains(x.Id))
        .ToListAsync()
    : new List<ProductVariant>();
            ViewBag.StoreStockList = storeStockList;
            ViewBag.MainStockList = isSuperAdmin ? productVariantStockList : null;
            return View(orderDetails);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> AssignStoreToOrderMarket([FromBody] AssignStoreModel model)
        {
            if (model == null || model.OrderMarketId == Guid.Empty || model.StoreId == Guid.Empty)
            {
                return BadRequest("Geçersiz veri.");
            }
            var orderMarket = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == model.OrderMarketId);
            if (orderMarket == null)
            {
                return NotFound();
            }
            orderMarket.StoreId = model.StoreId;
            await _UnitOfWork.Save(new CancellationToken());
            return Ok(new { success = true, message = "Sipariş mağazaya başarıyla atandı." });
        }

    }
}
