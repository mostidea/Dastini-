using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    public class OrdersMarketController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IOrderServiceMarket _OrderServiceMarket;

        public OrdersMarketController(IUnitOfWork unitOfWork, IOrderServiceMarket orderServiceMarket)
        {
            _UnitOfWork = unitOfWork;
            _OrderServiceMarket = orderServiceMarket;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string searchOrderNumber = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
        {
            var result = await _OrderServiceMarket.GetOrdersAsync(page, searchOrderNumber, pageSize, sortColumn, sortOrder);
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.SearchOrderNumber = searchOrderNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            return View(result.Orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).ToListAsync();
            var orderDetails = await _OrderServiceMarket.GetOrderDetailsByIdAsync(id);
            var orderMarket = orderDetails.First().OrderMarket;
            var storeStockList = orderMarket.StoreId.HasValue ? await _UnitOfWork.Repository<ProductStockOfStore>().Entities
                    .Where(x => x.StoreId == orderMarket.StoreId).ToListAsync() : new List<ProductStockOfStore>();
            var productVariantStockList = User.IsInRole("SuperAdmin") ? await _UnitOfWork.Repository<ProductVariant>().Entities
        .Where(x => orderDetails.Select(d => d.ProductVariantId).Distinct().Contains(x.Id)).ToListAsync() : new List<ProductVariant>();
            ViewBag.StoreStockList = storeStockList;
            ViewBag.MainStockList = User.IsInRole("SuperAdmin") ? productVariantStockList : null;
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
            orderMarket.StoreId = model.StoreId;
            await _UnitOfWork.Save(new CancellationToken());
            return Ok(new { success = true, message = "Sipariş mağazaya başarıyla atandı." });
        }

    }
}
