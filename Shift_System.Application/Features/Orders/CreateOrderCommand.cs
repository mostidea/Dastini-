using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Orders
{
    public class CreateOrderCommand : IRequest<Result<Guid>>, IMapFrom<Order>
    {
        [JsonIgnore]
        public Guid StoreId { get; set; }
        public string? Description { get; set; }
        public List<CreateOrderDetailDto>? OrderDetails { get; set; } = new List<CreateOrderDetailDto>();
    }

    public class CreateOrderDetailDto
    {
        public Guid ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
        public int Quantity { get; set; }
    }

    internal class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<NotificationHub> _HubContext;
        private readonly UserManager<AppUser> _UserManager;

        public CreateOrderCommandHandler(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _HubContext = hubContext;
            _UserManager = userManager;
        }

        public async Task<Result<Guid>> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            decimal totalPrice = 0;
            foreach (var detailDto in command.OrderDetails)
            {
                if (detailDto.Quantity < 1)
                {
                    return Result<Guid>.Failure($"Ürün adedi minimum 1 olmalıdır. Hatalı ürün ID: {detailDto.ProductId}");
                }
                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                var productVariant = await _unitOfWork.Repository<ProductVariant>().Entities.FirstOrDefaultAsync(x => x.ProductId == detailDto.ProductId);
                //if (product == null || product.IsDeleted == true)
                //{
                //    return Result<Guid>.Failure($"Ürün bulunamadı veya silinmiş: {detailDto.ProductId}");
                //}
                totalPrice += (decimal)productVariant.Price * detailDto.Quantity;
            }
            string orderNumber;
            do
            {
                var todayDate = DateTime.Now.ToString("yyyyMMdd");
                var randomCounter = new Random().Next(1, 9999); // 10 ile 99 arasında rastgele bir sayı
                orderNumber = $"SP{todayDate}-{randomCounter}";
            } while (await _unitOfWork.Repository<Order>().Entities.AnyAsync(o => o.OrderNumber == orderNumber));
            var order = new Order
            {
                OperationTypeId =  Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId),
                Description = !string.IsNullOrWhiteSpace(command.Description) ? command.Description : null,
                OrderNumber = orderNumber, // Oluşturulan order number burada atanıyor
                StoreId = command.StoreId,
                TotalPriceVatFree = totalPrice,
                TotalPrice = totalPrice * 1.18m,
            };
            await _unitOfWork.Repository<Order>().AddAsync(order);
            try
            {
                foreach (var detailDto in command.OrderDetails)
                {
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                    var productVariant = await _unitOfWork.Repository<ProductVariant>().Entities.FirstOrDefaultAsync(x => x.ProductId == detailDto.ProductId);
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = detailDto.ProductId,
                        ProductVariantId = detailDto.ProductVariantId,
                        Quantity = detailDto.Quantity,
                        UnitPrice = (decimal)productVariant.Price,
                    };
                    await _unitOfWork.Repository<OrderDetail>().AddAsync(orderDetail);
                    await _unitOfWork.Repository<Product>().UpdateAsync(product);
                }
                order.AddDomainEvent(new OrderCreatedEvent(order));
                await _unitOfWork.Save(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
                await _unitOfWork.Repository<Order>().DeleteAsync(order);
                await _unitOfWork.Save(cancellationToken);
                return Result<Guid>.Failure($"Sipariş kaydedilirken bir hata oluştu: {ex.Message}");
            }

            var OwnerUserId = _UserManager.Users.FirstOrDefaultAsync(x => x.UserName == "superadmin_User").Result.Id;
            string _MessageCompare = order.OrderNumber + " numaralı stok siparişi geldi";
            var _notifiDto = new Notification
            {
                Description = _MessageCompare,
                AppUserId = Guid.Parse(OwnerUserId).ToString(),
                DataId = order.Id,
                OperationTypeId = Guid.Parse(StaticValueHelpers.NewStockOrderOperationTypeId),
            };

            await _unitOfWork.Repository<Notification>().AddAsync(_notifiDto);
            await _unitOfWork.Save(cancellationToken);

            await _HubContext.Clients.User(OwnerUserId).SendAsync("ReceiveNotification", _MessageCompare);

            return Result<Guid>.Success(order.Id, Messages.Added_Success_TR);
        }
    }
}
