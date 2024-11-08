using MediatR;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Text.Json.Serialization;

namespace Shift_System.Application.Features.Orders.Commands
{
    public class CreateOrderCommand : IRequest<Result<Guid>>, IMapFrom<Order>
    {
        [JsonIgnore]  // Bu özelliği JSON ve Swagger'dan gizler
        public string UserId { get; set; } = string.Empty;
        public Guid PaymentMethodId { get; set; }
        public List<CreateOrderDetailDto>? OrderDetails { get; set; } = new List<CreateOrderDetailDto>(); // Sipariş detayları DTO listesi
    }

    public class CreateOrderDetailDto // Sipariş detaylarını temsil eden DTO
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
            // Kullanıcı kontrolü
            if (command.UserId == null)
            {
                return Result<Guid>.Failure(Messages.User_Not_Found_TR);
            }

            // PaymentMethod kontrolü
            var paymentMethodExists = await _unitOfWork.Repository<PaymentMethod>().GetByIdAsync(command.PaymentMethodId);
            if (paymentMethodExists == null)
            {
                return Result<Guid>.Failure(Messages.Invalid_Payment_Type_TR);
            }

            decimal totalPrice = 0; // Toplam fiyat hesaplama

            // Tüm sipariş detaylarını işleyerek fiyat hesaplama ve stok kontrolü
            foreach (var detailDto in command.OrderDetails)
            {
                // Minimum Quantity kontrolü
                if (detailDto.Quantity < 1)
                {
                    return Result<Guid>.Failure($"Ürün adedi minimum 1 olmalıdır. Hatalı ürün ID: {detailDto.ProductId}");
                }

                var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                if (product == null || product.IsDeleted == true)
                {
                    return Result<Guid>.Failure($"Ürün bulunamadı veya silinmiş: {detailDto.ProductId}");
                }

                // Stok kontrolü
                if (product.Stock < detailDto.Quantity)
                {
                    return Result<Guid>.Failure($"Stok yetersiz: {product.Name}");
                }

                // Ürün fiyatını adet ile çarpıp toplam fiyatı artırma
                totalPrice += (decimal)product.Price * detailDto.Quantity;
            }

            // Sipariş oluşturma
            var order = new Order
            {
                UserId = command.UserId,
                TotalPrice = totalPrice,
                PaymentMethodId = command.PaymentMethodId,
                CreatedBy = Guid.Parse(command.UserId),
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.Repository<Order>().AddAsync(order);
            try
            {
                // Sipariş detaylarını kaydetme ve stok güncelleme
                foreach (var detailDto in command.OrderDetails)
                {
                    var product = await _unitOfWork.Repository<Product>().GetByIdAsync(detailDto.ProductId);
                    // Sipariş detayı oluşturma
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
                    // Stok güncelleme
                    product.Stock -= detailDto.Quantity;
                    await _unitOfWork.Repository<Product>().UpdateAsync(product);
                }

                // Değişiklikleri veritabanına kaydetme
                await _unitOfWork.Save(cancellationToken);
            }
            catch (Exception ex)
            {
                // Eğer bir hata oluşursa siparişi geri al
                await _unitOfWork.Repository<Order>().DeleteAsync(order);
                await _unitOfWork.Save(cancellationToken);
                return Result<Guid>.Failure($"Sipariş kaydedilirken bir hata oluştu: {ex.Message}");
            }

            return Result<Guid>.Success(order.Id, Messages.Added_Success_TR);
        }
    }
}
