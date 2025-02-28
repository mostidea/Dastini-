using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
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
        private readonly IHubContext<NotificationHub> _HubContext;

        public OrderService(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _HubContext = hubContext;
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
                OperationTypeId = Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId),
            };

            await _unitOfWork.Repository<Notification>().AddAsync(_notifiDto);
            await _unitOfWork.Save(new CancellationToken());

            // 🔹 Anlık bildirim gönder
            await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _MessageCompare);

            return await Result<Guid>.SuccessAsync(_findOrder.Id, Messages.OrderConfirmed);
        }

    }
}
