using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Orders;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;
namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        private readonly IMediator _Mediator;
        public OrdersController(IMediator mediator, ApplicationDbContext dbContext)
        {
            _Mediator = mediator;
            _DbContext = dbContext;
        }

        // burada mağazanın verdiği stok siparişleri listelenecek
        // eğer superadmin ise tüm stok siparişleri görüyor ama bayi ise sadece kendi stok siparişlerini görüyor
        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Index()
        {
            var _checkSuperAdmin = User.IsInRole("SuperAdmin");
            if (_checkSuperAdmin)
            {
                var _result = await _DbContext.Orders.Include(x => x.OperationType).Include(x => x.OrderDetails)
                    .ThenInclude(od => od.Product).ToListAsync();
                return View(_result);
            }
            else
            {
                string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var _findStore = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _UserId);
                var _result = await _DbContext.Orders.Include(x => x.OperationType)
                    .Include(x => x.OrderDetails)
                    .ThenInclude(od => od.Product)
                    .Where(x => x.StoreId == _findStore.Id)
                    .ToListAsync();
                return View(_result);
            }
        }

        //burada ise mağazanın siparişine ait sipariş Detayları modal içerisinde görüntülenir.
        //Eğer o sipariş, mağazaya ait değilse görüntülenmez ama superadmin görebilir.
        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> DetailsById(Guid id)
        {
            var _checkSuperAdmin = User.IsInRole("SuperAdmin");
            if (_checkSuperAdmin)
            {
                var _findOrder = await _DbContext.Orders.FirstOrDefaultAsync(x => x.Id == id);
                var _result = await _DbContext.OrderDetails.Where(x => x.OrderId == _findOrder.Id).Include(x => x.Product).ToListAsync();
                return View(_result);
            }
            else
            {
                string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var _findStore = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _UserId);
                var _findOrder = await _DbContext.Orders.FirstOrDefaultAsync(x => x.Id == id && x.StoreId == _findStore.Id);
                var _result = await _DbContext.OrderDetails.Where(x => x.OrderId == _findOrder.Id).Include(x => x.Product).ToListAsync();
                return View(_result);
            }
        }

        //burada mağazanın stok sipariş kaydı yapılacak.
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddOrder(string? _description)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _findStore = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _UserId);
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            if (basket == null || !basket.Any())
            {
                return Json("Sepet boş.");
            }
            var createOrderCommand = new CreateOrderCommand
            {
                StoreId = _findStore.Id,
                Description = _description,

                OrderDetails = basket.Select(item => new CreateOrderDetailDto
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };
            var result = await _Mediator.Send(createOrderCommand);
            if (!result.Succeeded)
            {
                return Json(result);
            }
            else
            {
                HttpContext.Session.Remove("Basket");
                return Json(result);
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> ConfirmOrder(Guid id)
        {
            var _findOrder = await _DbContext.Orders.FindAsync(id);
            var _findDetails = await _DbContext.OrderDetails.Where(x => x.OrderId == _findOrder.Id).ToListAsync();
            foreach (var detail in _findDetails)
            {
                var existingStock = await _DbContext.ProductStockOfStores.FirstOrDefaultAsync(x => x.ProductId == detail.ProductId && x.StoreId == _findOrder.StoreId);
                if (existingStock != null)
                {
                    existingStock.Quantity += detail.Quantity;
                }
                else
                {
                    var _addModel = new ProductStockOfStore()
                    {
                        ProductId = detail.ProductId,
                        StoreId = _findOrder.StoreId,
                        Quantity = detail.Quantity,
                    };
                    await _DbContext.AddAsync(_addModel);
                }
            }
            _findOrder.OperationTypeId = Guid.Parse("e7b10ead-1f37-4be8-d4bf-08dd3eaa4597");
            await _DbContext.SaveChangesAsync();
            return Json(new
            {
                success = true,
                message = Messages.OrderConfirmed
            });
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> RejectOrder(Guid id)
        {
            var _findOrder = await _DbContext.Orders.FindAsync(id);
            _findOrder.OperationTypeId = Guid.Parse("e7b10ead-1f37-4be8-d4bf-08dd3eaa4594"); // Reddetme için uygun GUID
            await _DbContext.SaveChangesAsync();
            return Json(new
            {
                success = true,
                message = Messages.OrderRejected
            });
        }

    }
}
