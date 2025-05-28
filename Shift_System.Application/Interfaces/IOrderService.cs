using System.Linq.Expressions;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Orders;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Result<Guid>> ConfirmOrder(Guid orderId);
        Task<(List<Order> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc");
        Task<List<OrderDetail>> GetOrderDetailsByIdAsync(Guid orderId);
        Task<Result<Guid>> RejectOrderAsync(Guid id, string rejectedAnswer);
        Task<Result<Guid>> AddOrderAsync(string? description);
    }

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub> _HubContext;
        private readonly IHttpContextAccessor _HttpContextAccessor;
        private readonly IMediator _Mediator;
        private readonly IUserLogSaveService _UserLogSaveService;
        public OrderService(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, IHttpContextAccessor httpContextAccessor, IMediator mediator, IUserLogSaveService userLogSaveService)
        {
            _unitOfWork = unitOfWork;
            _HubContext = hubContext;
            _HttpContextAccessor = httpContextAccessor;
            _Mediator = mediator;
            _UserLogSaveService = userLogSaveService;
        }

        public async Task<Result<Guid>> ConfirmOrder(Guid orderId)
        {
            var _findOrder = await _unitOfWork.Repository<Order>().Entities
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (_findOrder == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            var _findDetails = await _unitOfWork.Repository<OrderDetail>().Entities
                .Where(x => x.OrderId == _findOrder.Id)
                .ToListAsync();

            foreach (var detail in _findDetails)
            {
                // 🔹 Mağaza stoğuna ekle
                var existingStock = await _unitOfWork.Repository<ProductStockOfStore>().Entities
                    .FirstOrDefaultAsync(x => x.ProductId == detail.ProductId
                                            && x.ProductVariantId == detail.ProductVariantId
                                            && x.StoreId == _findOrder.StoreId);

                if (existingStock != null)
                {
                    existingStock.Quantity += detail.Quantity; // Stok artır
                }
                else
                {
                    var _addModel = new ProductStockOfStore()
                    {
                        ProductId = detail.ProductId,
                        ProductVariantId = detail.ProductVariantId,
                        StoreId = _findOrder.StoreId,
                        Quantity = detail.Quantity,
                    };
                    await _unitOfWork.Repository<ProductStockOfStore>().AddAsync(_addModel);
                }

                // ✅ **Ana Stoktan Düşme İşlemi (ProductVariant üzerinden)**
                var productVariant = await _unitOfWork.Repository<ProductVariant>().Entities
                    .FirstOrDefaultAsync(x => x.Id == detail.ProductVariantId);
                if (productVariant != null)
                {
                    productVariant.Stock -= detail.Quantity; // **Ana Stoktan düş**
                    if (productVariant.Stock < 0) productVariant.Stock = 0; // Negatif stok olmasın
                    await _unitOfWork.Repository<ProductVariant>().UpdateAsync(productVariant);
                }
            }

            _findOrder.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderCompletedOperationTypeId);

            var storeOwnerId = await _unitOfWork.Repository<Store>().Entities
                .Where(x => x.Id == _findOrder.StoreId)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync();

            string _MessageCompare = _findOrder.OrderNumber + " numaralı " + Messages.OrderConfirmNotification;

            var _notifiDto = new Notification
            {
                Description = _MessageCompare,
                AppUserId = Guid.Parse(storeOwnerId).ToString(),
                DataId = _findOrder.Id,
                OperationTypeId = Guid.Parse(StaticValueHelpers.NewStockOrderOperationTypeId),
            };

            await _unitOfWork.Repository<Notification>().AddAsync(_notifiDto);
            await _unitOfWork.Save(new CancellationToken());

            // 🔹 Anlık bildirim gönder
            await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _MessageCompare);

            return await Result<Guid>.SuccessAsync(_findOrder.Id, Messages.OrderConfirmed);
        }

        public async Task<(List<Order> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(string dateFilter = "", int page = 1, string searchQuery = "", int pageSize = 250, string sortColumn = "CreatedDate", string sortOrder = "desc")
        {
            var user = _HttpContextAccessor.HttpContext.User;
            string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = user.IsInRole("SuperAdmin");
            bool isOrdersAdmin = user.IsInRole("OrdersAdmin");

            var ordersQuery = _unitOfWork.Repository<Order>().Entities.Include(o => o.OperationType).AsQueryable();

            if (!isSuperAdmin && !isOrdersAdmin)
            {
                var storeId = _unitOfWork.Repository<Store>().Entities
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

            ordersQuery = sortOrder.ToLower() == "asc"
                ? ordersQuery.OrderBy(sortingColumns[sortColumn])
                : ordersQuery.OrderByDescending(sortingColumns[sortColumn]);

            int totalItems = await ordersQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var orders = await ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return (orders, totalItems, totalPages, page);
        }

        public async Task<List<OrderDetail>> GetOrderDetailsByIdAsync(Guid orderId)
        {
            var user = _HttpContextAccessor.HttpContext.User;
            bool isSuperAdmin = user.IsInRole("SuperAdmin");
            bool isOrdersAdmin = user.IsInRole("OrdersAdmin");

            if (isSuperAdmin || isOrdersAdmin)
            {
                return await _unitOfWork.Repository<OrderDetail>().Entities
                    .Where(x => x.Order.Id == orderId)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.Neighbourhood) // ✅ Eklenen doğru include
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.District)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.City)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.AppUser)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.OperationType)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductImages)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductVariants)
                    .ToListAsync();
            }
            else
            {
                string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                var store = await _unitOfWork.Repository<Store>().Entities
                    .Include(s => s.Neighbourhood) // ✅ Burada da eklendi
                    .Include(s => s.District)
                    .Include(s => s.City)
                    .Include(s => s.AppUser)
                    .FirstOrDefaultAsync(x => x.UserId == userId);

                if (store == null)
                {
                    return new List<OrderDetail>(); // Mağaza bulunamazsa boş liste döndür
                }

                return await _unitOfWork.Repository<OrderDetail>().Entities
                    .Where(x => x.Order.Id == orderId && x.Order.StoreId == store.Id)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.Neighbourhood) // ✅ Eklenen doğru include
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.District)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.City)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.Store)
                            .ThenInclude(s => s.AppUser)
                    .Include(x => x.Order)
                        .ThenInclude(o => o.OperationType)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductImages)
                    .Include(x => x.Product)
                        .ThenInclude(p => p.ProductVariants)
                    .ToListAsync();
            }
        }

        public async Task<Result<Guid>> RejectOrderAsync(Guid id, string rejectedAnswer)
        {
            var _findOrder = await _unitOfWork.Repository<Order>().Entities.FirstAsync(x => x.Id == id);
            if (_findOrder == null)
            {
                return await Result<Guid>.FailureAsync("Sipariş bulunamadı.");
            }

            var storeOwnerId = await _unitOfWork.Repository<Store>().Entities
                .Where(x => x.Id == _findOrder.StoreId)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync();

            string _messageCompare = $"{_findOrder.OrderNumber} numaralı stok siparişiniz reddedildi.";

            _findOrder.RejectedAnswer = rejectedAnswer;
            _findOrder.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId);

            var _dtoNotifi = new Notification
            {
                Description = _messageCompare,
                DataId = id,
                OperationTypeId = Guid.Parse(StaticValueHelpers.OrderRejectedOperationTypeId),
                AppUserId = storeOwnerId,
            };

            await _unitOfWork.Repository<Notification>().AddAsync(_dtoNotifi);
            await _unitOfWork.Save(new CancellationToken());

            await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _messageCompare);
            await _unitOfWork.Save(new CancellationToken());

            return await Result<Guid>.SuccessAsync(id, Messages.OrderRejected);
        }

        public async Task<Result<Guid>> AddOrderAsync(string? description)
        {
            var user = _HttpContextAccessor.HttpContext.User;
            string userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            var store = await _unitOfWork.Repository<Store>().Entities
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (store == null)
            {
                return await Result<Guid>.FailureAsync("Mağaza bulunamadı.");
            }

            var basket = _HttpContextAccessor.HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            if (basket == null || !basket.Any())
            {
                return await Result<Guid>.FailureAsync("Sepet boş.");
            }

            var createOrderCommand = new CreateOrderCommand
            {
                StoreId = store.Id,
                Description = description,
                OrderDetails = basket.Select(item => new CreateOrderDetailDto
                {
                    ProductVariantId = item.ProductVariantId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };

            var result = await _Mediator.Send(createOrderCommand);

            if (result.Succeeded)
            {
                _HttpContextAccessor.HttpContext.Session.Remove("Basket");
            }

            await _UserLogSaveService.SaveLog(userId, Guid.Parse(StaticValueHelpers.NewStockOrderOperationTypeId));

            return result;
        }
    }
}
