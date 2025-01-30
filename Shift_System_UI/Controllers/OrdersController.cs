using System.Security.Claims;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application;
using Shift_System.Application.Features.Orders;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderService _OrderService;
        private readonly ApplicationDbContext _DbContext;
        private readonly IHubContext<NotificationHub> _HubContext;
        private readonly IMediator _Mediator;
        public OrdersController(IMediator mediator, ApplicationDbContext dbContext, IOrderService orderService, IHubContext<NotificationHub> hubContext)
        {
            _Mediator = mediator;
            _DbContext = dbContext;
            _OrderService = orderService;
            _HubContext = hubContext;
        }

        // burada mağazanın verdiği stok siparişleri listelenecek
        // eğer superadmin ise tüm stok siparişleri görüyor ama bayi ise sadece kendi stok siparişlerini görüyor
        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> Index()
        {
            //var _checkSuperAdmin = User.IsInRole("SuperAdmin");
            //if (_checkSuperAdmin)
            //{
            //    var _result = await _DbContext.Orders.Include(x => x.OperationType).Include(x => x.OrderDetails)
            //        .ThenInclude(od => od.Product).ToListAsync();
            //    return View(_result);
            //}
            //else
            //{
            //    string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //    var _findStore = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _UserId);
            //    var _result = await _DbContext.Orders.Include(x => x.OperationType)
            //        .Include(x => x.OrderDetails)
            //        .ThenInclude(od => od.Product)
            //        .Where(x => x.StoreId == _findStore.Id)
            //        .ToListAsync();
            //    return View(_result);
            //}
            return View();
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<JsonResult> GetOrders(string dateFilter, int page = 1, int pageSize = 10)
        {
            using (var _cnn = DapperContext.CreateConnection())
            {
                string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                // Kullanıcının mağazasını bul
                string storeQuery = "SELECT Id FROM Stores WHERE UserId = @UserId";
                var storeId = await _cnn.ExecuteScalarAsync<Guid?>(storeQuery, new { UserId = _UserId });
                string dateCondition = "";
                switch (dateFilter)
                {
                    case "daily":
                        dateCondition = "AND o.CreatedDate >= DATEADD(DAY, -1, GETDATE())";
                        break;
                    case "weekly":
                        dateCondition = "AND o.CreatedDate >= DATEADD(WEEK, -1, GETDATE())";
                        break;
                    case "monthly":
                        dateCondition = "AND o.CreatedDate >= DATEADD(MONTH, -1, GETDATE())";
                        break;
                    case "3months":
                        dateCondition = "AND o.CreatedDate >= DATEADD(MONTH, -3, GETDATE())";
                        break;
                    case "all":
                    default:
                        dateCondition = "";
                        break;
                }
                string query = $@"
            SELECT o.Id, o.OrderNumber, o.TotalPrice, o.IsPaid, o.CreatedDate, 
                   ot.Name AS OperationTypeName, o.Description
            FROM Orders o
            LEFT JOIN OperationTypes ot ON o.OperationTypeId = ot.Id
            WHERE o.StoreId = @StoreId {dateCondition}
            ORDER BY o.CreatedDate DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            SELECT COUNT(*) FROM Orders o WHERE o.StoreId = @StoreId {dateCondition};
        ";
                var parameters = new { StoreId = storeId, Offset = (page - 1) * pageSize, PageSize = pageSize };
                var multi = await _cnn.QueryMultipleAsync(query, parameters);
                var orders = (await multi.ReadAsync()).ToList();
                int totalCount = await multi.ReadFirstOrDefaultAsync<int>();
                return Json(new { success = true, data = orders, totalCount = totalCount });
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<JsonResult> SearchOrders(string orderNumber)
        {
            using (var _cnn = DapperContext.CreateConnection())
            {
                if (string.IsNullOrEmpty(orderNumber))
                {
                    return Json(new { success = false, message = "Arama için sipariş numarası giriniz." });
                }
                string query = @"
            SELECT o.Id, o.OrderNumber, o.TotalPrice, o.IsPaid, o.CreatedDate, 
                   ot.Name AS OperationTypeName, o.Description
            FROM Orders o
            LEFT JOIN OperationTypes ot ON o.OperationTypeId = ot.Id
            WHERE o.OrderNumber LIKE @OrderNumber
            ORDER BY o.CreatedDate DESC;
        ";
                var orders = await _cnn.QueryAsync(query, new { OrderNumber = $"%{orderNumber}%" });
                if (orders.Any())
                {
                    return Json(new { success = true, data = orders });
                }
                else
                {
                    return Json(new { success = false, message = "Sonuç bulunamadı." });
                }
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
                var _result = await _DbContext.OrderDetails
                    .Where(x => x.Order.Id == id)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.OperationType)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductImages)
                    .ToListAsync();
                return View(_result);
            }
            else
            {
                string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var _findStore = await _DbContext.Stores.FirstOrDefaultAsync(x => x.UserId == _UserId);
                if (_findStore == null)
                {
                    return NotFound("Mağaza bulunamadı.");
                }
                var _result = await _DbContext.OrderDetails
    .Where(x => x.Order.Id == id && x.Order.StoreId == _findStore.Id)
    .Include(x => x.Order)
        .ThenInclude(o => o.Store)
    .Include(x => x.Order)
        .ThenInclude(o => o.OperationType)
    .Include(x => x.Product)
        .ThenInclude(p => p.ProductImages)
    .ToListAsync();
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
            var result = await _OrderService.ConfirmOrder(id);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmOrderPaid(Guid id)
        {
            var _findOrder = await _DbContext.Orders.FindAsync(id);
            _findOrder.IsPaid = true;
            _DbContext.Update(_findOrder);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.PaymentSuccess });
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> RejectOrder(Guid id, string rejectedAnswer)
        {
            var _findOrder = await _DbContext.Orders.FindAsync(id);
            var storeOwnerId = await _DbContext.Stores.Where(x => x.Id == _findOrder.StoreId).Select(x => x.UserId).FirstOrDefaultAsync();

            string _messageCompare = _findOrder.OrderNumber + " numaralı stok siparişiniz reddedildi";

            if (_findOrder != null)
            {
                _findOrder.RejectedAnswer = rejectedAnswer;
            }

            var _dtoNotifi = new Notification
            {
                Description = _messageCompare,
                OperationTypeId = Guid.Parse("278A2E33-8BA7-465F-A478-08DD4054B2A1"),
                AppUserId = storeOwnerId,
            };

            await _DbContext.Notifications.AddAsync(_dtoNotifi);
            await _DbContext.SaveChangesAsync();
            _findOrder.OperationTypeId = Guid.Parse("278A2E33-8BA7-465F-A478-08DD4054B2A1");

            await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _messageCompare);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.OrderRejected });
        }

    }
}
