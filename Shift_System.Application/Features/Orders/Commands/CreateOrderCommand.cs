using MediatR;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Features.Orders.Events;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Text.Json.Serialization;

namespace Shift_System.Application.Features.Orders.Commands
{
    public class CreateOrderCommand : IRequest<Result<Guid>>, IMapFrom<Order>
    {
        [JsonIgnore]
        public string UserId { get; set; } = string.Empty;
        public string? Merchant_oid { get; set; } = string.Empty;

        public Guid PaymentMethodId { get; set; }
        public Guid AddressId { get; set; }

        public List<CreateOrderDetailDto>? OrderDetails { get; set; } = new List<CreateOrderDetailDto>();
    }

    public class CreateOrderDetailDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    internal class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrderCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            if (command.UserId == null)
            {
                return Result<Guid>.Failure(Messages.User_Not_Found_TR);
            }

            var paymentMethodExists = await _unitOfWork.Repository<PaymentMethod>().GetByIdAsync(command.PaymentMethodId);
            if (paymentMethodExists == null)
            {
                return Result<Guid>.Failure(Messages.Invalid_Payment_Type_TR);
            }

            decimal totalPrice = 0;

            foreach (var detailDto in command.OrderDetails)
            {
                if (detailDto.Quantity < 1)
                {
                    return Result<Guid>.Failure($"Ürün adedi minimum 1 olmalıdır. Hatalı ürün ID: {detailDto.ProductId}");
                }

                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                if (product == null || product.IsDeleted == true)
                {
                    return Result<Guid>.Failure($"Ürün bulunamadı veya silinmiş: {detailDto.ProductId}");
                }

                //if (product.Stock < detailDto.Quantity)
                //{
                //    return Result<Guid>.Failure($"Stok yetersiz: {product.Name}");
                //}

                totalPrice += (decimal)product.Price * detailDto.Quantity;
            }

            var order = new Order
            {
                AddressId = command.AddressId,
                Merchant_oid = command.Merchant_oid,
                IsPaid = true,
                UserId = command.UserId,
                TotalPrice = totalPrice,
                PaymentMethodId = command.PaymentMethodId,
                CreatedBy = Guid.Parse(command.UserId),
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Order>().AddAsync(order);

            try
            {
                foreach (var detailDto in command.OrderDetails)
                {
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = detailDto.ProductId,
                        Quantity = detailDto.Quantity,
                        UnitPrice = (decimal)product.Price,
                        CreatedBy = Guid.Parse(command.UserId),
                        CreatedDate = DateTime.Now
                    };
                    await _unitOfWork.Repository<OrderDetail>().AddAsync(orderDetail);

                    // product.Stock -= detailDto.Quantity;
                    await _unitOfWork.Repository<Product>().UpdateAsync(product);
                }

                order.AddDomainEvent(new OrderCreatedEvent(order)); // Sipariş başarıyla eklendiğinde Domain Event tetikleniyor
                await _unitOfWork.Save(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
                await _unitOfWork.Repository<Order>().DeleteAsync(order);
                await _unitOfWork.Save(cancellationToken);
                return Result<Guid>.Failure($"Sipariş kaydedilirken bir hata oluştu: {ex.Message}");
            }

            return Result<Guid>.Success(order.Id, Messages.Added_Success_TR);
        }
    }
}
