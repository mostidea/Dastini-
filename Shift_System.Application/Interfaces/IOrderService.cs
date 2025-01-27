using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IOrderService
    {
        Task<Result<Guid>> ConfirmOrder(Guid orderId);
    }
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _NotificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public OrderService(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
            _NotificationService = notificationService;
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
    .Where(x => x.OrderId == _findOrder.Id).ToListAsync();
            foreach (var detail in _findDetails)
            {
                var existingStock = await _unitOfWork.Repository<ProductStockOfStore>().Entities
                    .FirstOrDefaultAsync(x => x.ProductId == detail.ProductId && x.StoreId == _findOrder.StoreId);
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
                    await _unitOfWork.Repository<ProductStockOfStore>().AddAsync(_addModel);
                }
            }
            _findOrder.OperationTypeId = Guid.Parse("e7b10ead-1f37-4be8-d4bf-08dd3eaa4597");

            var storeOwnerId = await _unitOfWork.Repository<Store>().Entities.Where(x => x.Id == _findOrder.StoreId)
                .Select(x => x.UserId).FirstOrDefaultAsync();
            var _notifiDto = new Notification
            {
                Description = _findOrder.OrderNumber + " numaralı " + Messages.OrderConfirmNotification,
                AppUserId = Guid.Parse(storeOwnerId).ToString(),
                OperationTypeId = Guid.Parse("e7b10ead-1f37-4be8-d4bf-08dd3eaa4597"),
            };
            await _unitOfWork.Repository<Notification>().AddAsync(_notifiDto);
            await _unitOfWork.Save(new CancellationToken());
            //burada anlık bildirim gönderiyoruz UserId bazlı, (SignalR) ve kaydedilecek
            await _hubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _findOrder.OrderNumber + " numaralı " + Messages.OrderConfirmNotification);
            return await Result<Guid>.SuccessAsync(_findOrder.Id, Messages.OrderConfirmed);
        }

    }
}
