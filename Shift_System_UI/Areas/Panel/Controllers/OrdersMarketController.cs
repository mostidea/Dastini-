using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    public class OrdersMarketController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private const int PageSize = 250;

        public OrdersMarketController(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index(int page = 1)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _findStore = _UnitOfWork.Repository<Store>().Entities.FirstOrDefault(x => x.UserId == _UserId);

            var _findCity = _UnitOfWork.Repository<City>().Entities
                .Where(x => x.Id == _findStore.CityId).Select(x => x.Name).FirstOrDefault();
            ViewBag.CityName = _findCity;

            var ordersQuery = _UnitOfWork.Repository<OrderMarket>().Entities
                .Include(x => x.OperationType)
                .Include(x => x.Address).ThenInclude(a => a.City)
                .Include(x => x.Address).ThenInclude(a => a.District)
                .Include(x => x.Address).ThenInclude(a => a.Neighbourhood)
                .Include(x => x.City)
                .Include(x => x.District)
                .Include(x => x.Neighbourhood)
                .Include(x => x.OrderDetailMarkets).ThenInclude(x => x.Product)
                .Where(x => x.StoreId == _findStore.Id)
                .OrderByDescending(x => x.CreatedDate);

            int totalItems = ordersQuery.Count();
            var orders = ordersQuery.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / PageSize);

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            var orderDetails = await _UnitOfWork.Repository<OrderDetailMarket>().Entities
                .Include(x => x.OrderMarket).ThenInclude(x => x.Address)
                    .ThenInclude(a => a.City)
                .Include(x => x.OrderMarket).ThenInclude(x => x.Address)
                    .ThenInclude(a => a.District)
                .Include(x => x.OrderMarket).ThenInclude(x => x.Address)
                    .ThenInclude(a => a.Neighbourhood)
                .Include(x => x.OrderMarket).ThenInclude(x => x.City)
                .Include(x => x.OrderMarket).ThenInclude(x => x.District)
                .Include(x => x.OrderMarket).ThenInclude(x => x.Neighbourhood)
                .Include(x => x.Product).ThenInclude(x => x.ProductVariants)
                .Include(x => x.OrderMarket)
                .Where(x => x.OrderMarketId == id)
                .ToListAsync();
            var storeId = orderDetails.First().OrderMarket.StoreId;

            List<ProductStockOfStore> stockList = new();
            if (storeId.HasValue)
            {
                stockList = await _UnitOfWork.Repository<ProductStockOfStore>().Entities
                    .Where(x => x.StoreId == storeId).ToListAsync();
            }

            ViewBag.StoreStockList = stockList;
            return View(orderDetails);
        }

    }
}
