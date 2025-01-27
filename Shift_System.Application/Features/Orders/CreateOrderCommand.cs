using System.Text.Json.Serialization;
using MediatR;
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
            string orderNumber;
            do
            {
                var todayDate = DateTime.Now.ToString("yyyyMMdd");
                var randomCounter = new Random().Next(10, 99); // 10 ile 99 arasında rastgele bir sayı
                orderNumber = $"SP{todayDate}-{randomCounter}";
            } while (await _unitOfWork.Repository<Order>().Entities.AnyAsync(o => o.OrderNumber == orderNumber));
            var order = new Order
            {
                OperationTypeId = Guid.Parse("E7B10EAD-1F37-4BE8-D4BF-08DD3EAA4591"),
                Description = !string.IsNullOrWhiteSpace(command.Description) ? command.Description : null,
                OrderNumber = orderNumber, // Oluşturulan order number burada atanıyor
                IsPaid = true,
                StoreId = command.StoreId,
                TotalPrice = totalPrice,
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
            return Result<Guid>.Success(order.Id, Messages.Added_Success_TR);
        }
    }
}
