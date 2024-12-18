using MediatR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Warehouse.Queries
{
    public class GetWarehouseQuery : IRequest<Result<List<WarehouseDto>>>
    {
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class GetWarehouseQueryHandler : IRequestHandler<GetWarehouseQuery, Result<List<WarehouseDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetWarehouseQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<WarehouseDto>>> Handle(GetWarehouseQuery query, CancellationToken cancellationToken)
        {
            var warehousesQuery = _unitOfWork.Repository<Domain.Entities.Tables.Warehouse>().Entities
                .Include(x => x.ProductStocks)
                .ThenInclude(x => x.Product)
                .Select(warehouse => new
                {
                    warehouse.Id,
                    warehouse.Name,
                    warehouse.Description,
                    ProductCount = warehouse.ProductStocks.Count(),
                    OrderCount = warehouse.OrderDetails.Count(),
                    CreatedBy = warehouse.CreatedBy
                })
                .AsQueryable();
            if (query.IsAdmin)
            {
                warehousesQuery = warehousesQuery.Where(x => x.CreatedBy == query.UserId);
            }
            var warehouses = await warehousesQuery.ToListAsync(cancellationToken);
            var warehouseDtos = warehouses.Select(x => new WarehouseDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ProductCount = x.ProductCount,
                OrderCount = x.OrderCount
            }).ToList();

            return await Result<List<WarehouseDto>>.SuccessAsync(warehouseDtos, Messages.Data_Listed);
        }
    }
}
