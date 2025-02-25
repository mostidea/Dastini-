using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    public class OrdersMarketController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        public OrdersMarketController(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _findStore = _UnitOfWork.Repository<Store>().Entities.Where(x => x.UserId == _UserId).FirstOrDefault();

            var _findCity = _UnitOfWork.Repository<City>().Entities.FirstOrDefault(x => x.Id == _findStore.CityId).Name;
            ViewBag.CityName = _findCity;


            var _findOrders = _UnitOfWork.Repository<OrderMarket>().Entities.Include(x => x.OrderDetailMarkets).ThenInclude(x => x.Product).Where(x => x.StoreId == _findStore.Id).ToList();
            return View(_findOrders);
        }


    }
}
