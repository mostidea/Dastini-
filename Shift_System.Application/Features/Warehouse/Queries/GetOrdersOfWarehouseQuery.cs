using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Warehouse.Queries
{
    public class GetOrdersOfWarehouseQuery : IRequest<Result<List<OrderDetailModel>>>
    {
        public Guid WarehouseId { get; set; }
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class GetOrdersOfWarehouseQueryHandler : IRequestHandler<GetOrdersOfWarehouseQuery, Result<List<OrderDetailModel>>>
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly string _baseUrl;

        public GetOrdersOfWarehouseQueryHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _UnitOfWork = unitOfWork;
            _baseUrl = configuration["BaseUIUrl"]; // Base URL ayarını yapılandırmadan al
        }

        public async Task<Result<List<OrderDetailModel>>> Handle(GetOrdersOfWarehouseQuery query, CancellationToken cancellationToken)
        {
            // Depo kontrolü (Admin için CreatedBy kontrolü yapılır)
            var warehouseQuery = _UnitOfWork.Repository<Domain.Entities.Tables.Warehouse>().Entities
                .Where(x => x.Id == query.WarehouseId);
            if (query.IsAdmin)
            {
                warehouseQuery = warehouseQuery.Where(x => x.CreatedBy == query.UserId);
            }
            var warehouseControl = await warehouseQuery.FirstOrDefaultAsync(cancellationToken);
            if (warehouseControl == null)
            {
                return await Result<List<OrderDetailModel>>.FailureAsync("Depo bulunamadı veya erişim yetkiniz yok.");
            }
            // Siparişleri getir
            var orders = await _UnitOfWork.Repository<Domain.Entities.Tables.OrderDetail>().Entities
                .Include(x => x.Product.ProductImages)
                .Include(x => x.OperationType)
                .Where(x => x.WarehouseId == query.WarehouseId)
                .Select(order => new OrderDetailModel
                {
                    CreatedDate = order.CreatedDate,
                    ProductId = order.Product.Id,
                    ProductName = order.Product.Name,
                    Quantity = order.Quantity.Value,
                    UnitPrice = order.UnitPrice.Value,
                    OperationTypeName = order.OperationType.Name,
                    ImageUrl = order.Product.ProductImages
                                    .FirstOrDefault(x => x.Showcase == true) != null
                                    ? $"{_baseUrl}/Uploads/{order.Product.ProductImages.FirstOrDefault(x => x.Showcase == true).ImageUrl}"
                                    : $"{_baseUrl}/images/default-product.png"
                })
                .ToListAsync(cancellationToken);
            return Result<List<OrderDetailModel>>.Success(orders, "Siparişler başarıyla getirildi.");
        }
    }
}
