using System.Linq.Expressions;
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

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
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




        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        [HttpGet]
        public async Task<IActionResult> Index(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            bool isOrdersAdmin = User.IsInRole("OrdersAdmin");

            var ordersQuery = _DbContext.Orders
                .Include(o => o.OperationType)
                .AsQueryable();

            if (!isSuperAdmin && !isOrdersAdmin)
            {
                var storeId = _DbContext.Stores
                    .Where(s => s.UserId == userId)
                    .Select(s => s.Id)
                    .FirstOrDefault();

                if (storeId != Guid.Empty)
                {
                    ordersQuery = ordersQuery.Where(o => o.StoreId == storeId);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                ordersQuery = ordersQuery.Where(o => o.OrderNumber.Contains(searchQuery));
            }

            ordersQuery = dateFilter switch
            {
                "daily" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddDays(-1)),
                "weekly" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddDays(-7)),
                "monthly" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddMonths(-1)),
                "3months" => ordersQuery.Where(o => o.CreatedDate >= DateTime.Now.AddMonths(-3)),
                _ => ordersQuery
            };

            // Sıralama için geçerli sütunlar
            Dictionary<string, Expression<Func<Order, object>>> sortingColumns = new()
    {
        { "OrderNumber", o => o.OrderNumber },
        { "TotalPrice", o => o.TotalPrice },
        { "OperationTypeName", o => o.OperationType.Name },
        { "CreatedDate", o => o.CreatedDate },
        { "IsPaid", o => o.IsPaid }
    };

            if (!sortingColumns.ContainsKey(sortColumn))
            {
                sortColumn = "CreatedDate";
            }

            // Sıralama işlemi
            ordersQuery = sortOrder.ToLower() == "asc"
                ? ordersQuery.OrderBy(sortingColumns[sortColumn])
                : ordersQuery.OrderByDescending(sortingColumns[sortColumn]);

            int totalItems = await ordersQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var orders = await ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.SearchQuery = searchQuery;
            ViewBag.PageSize = pageSize;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortOrder = sortOrder;
            ViewBag.DateFilter = dateFilter;

            return View(orders);
        }




        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin,Dealer")]
        public async Task<IActionResult> DetailsById(Guid id)
        {
            var _checkOrdersAdmin = User.IsInRole("OrdersAdmin");
            var _checkSuperAdmin = User.IsInRole("SuperAdmin");
            if (_checkSuperAdmin || _checkOrdersAdmin)
            {
                var _result = await _DbContext.OrderDetails
                    .Where(x => x.Order.Id == id)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.City).ThenInclude(x => x.Districts).ThenInclude(x => x.Neighbourhoods) // Store -> City tablosu eklendi
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.AppUser) // Store -> AppUser tablosu eklendi
                    .Include(x => x.Order)
                        .ThenInclude(o => o.OperationType)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductImages)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductVariants) // Product -> ProductVariants tablosu eklendi
                    .ToListAsync();
                return View(_result);
            }
            else
            {
                string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var _findStore = await _DbContext.Stores
                    .Include(s => s.City) // Store -> City tablosu
                    .Include(s => s.AppUser) // Store -> AppUser tablosu
                    .FirstOrDefaultAsync(x => x.UserId == _UserId);
                if (_findStore == null)
                {
                    return NotFound("Mağaza bulunamadı.");
                }
                var _result = await _DbContext.OrderDetails
    .Where(x => x.Order.Id == id && x.Order.StoreId == _findStore.Id)
    .Include(x => x.Order)
        .ThenInclude(o => o.Store)
            .ThenInclude(s => s.City).ThenInclude(x => x.Districts).ThenInclude(x => x.Neighbourhoods) // Store -> City tablosu eklendi
    .Include(x => x.Order)
        .ThenInclude(o => o.Store)
            .ThenInclude(s => s.AppUser) // Store -> AppUser tablosu eklendi
    .Include(x => x.Order)
        .ThenInclude(o => o.OperationType)
    .Include(x => x.Product)
        .ThenInclude(p => p.ProductImages)
    .Include(x => x.Product)
        .ThenInclude(p => p.ProductVariants) // Product -> ProductVariants tablosu eklendi
    .ToListAsync();
                return View(_result);
            }
        }

        //burada mağazanın stok sipariş kaydı yapılacak.
        [HttpGet]
        [Authorize(Roles = "Dealer")]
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
                    ProductVariantId = item.ProductVariantId,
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

        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
        [HttpGet]
        public async Task<IActionResult> ConfirmOrder(Guid id)
        {
            var result = await _OrderService.ConfirmOrder(id);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
        public async Task<IActionResult> ConfirmOrderPaid(Guid id)
        {
            var _findOrder = await _DbContext.Orders.FindAsync(id);
            _findOrder.IsPaid = true;
            _DbContext.Update(_findOrder);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.PaymentSuccess });
        }

        [Authorize(Roles = "SuperAdmin,OrdersAdmin")]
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
                DataId = id,
                OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId),
                AppUserId = storeOwnerId,
            };

            await _DbContext.Notifications.AddAsync(_dtoNotifi);
            await _DbContext.SaveChangesAsync();
            //_findOrder.OperationTypeId = Guid.Parse("278A2E33-8BA7-465F-A478-08DD4054B2A1");
            _findOrder.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId);

            await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _messageCompare);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.OrderRejected });
        }

    }
}
