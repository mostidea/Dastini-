using MediatR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Warehouse.Queries
{
    public class GetProductsOfWarehouseQuery : IRequest<Result<List<GetAllProductsDto>>>
    {
        public Guid WarehouseId { get; set; }
        public Guid UserId { get; set; }
        public bool IsAdmin { get; set; }
    }


    public class GetProductsOfWarehouseQueryHandler : IRequestHandler<GetProductsOfWarehouseQuery, Result<List<GetAllProductsDto>>>
    {
        private readonly IUnitOfWork _UnitOfWork;

        public GetProductsOfWarehouseQueryHandler(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetProductsOfWarehouseQuery query, CancellationToken cancellationToken)
        {
            // Veritabanı sorgusu
            var warehousesQuery = _UnitOfWork.Repository<Domain.Entities.Tables.Warehouse>().Entities.AsQueryable()
                .Include(x => x.ProductStocks)
                .ThenInclude(x => x.Product)
                .ThenInclude(p => p.ProductImages)
                .Where(x => x.Id == query.WarehouseId);

            // Eğer kullanıcı admin değilse CreatedBy filtrelemesi yap
            if (!query.IsAdmin)
            {
                warehousesQuery = warehousesQuery.Where(x => x.CreatedBy == query.UserId);
            }

            var warehouseData = await warehousesQuery
                .Select(warehouse => new
                {
                    warehouse.Id,
                    warehouse.Name,
                    warehouse.Description,
                    Products = warehouse.ProductStocks.Select(ps => new GetAllProductsDto
                    {
                        Id = ps.Product.Id,
                        Name = ps.Product.Name,
                        Description = ps.Product.Description,
                        Price = ps.Product.Price,
                        Status = ps.Product.Status,
                        IsDeleted = ps.Product.IsDeleted,
                        Stock = ps.Quantity,
                        ProductImages = ps.Product.ProductImages
                            .Where(pi => pi.IsDeleted != true)
                            .Select(pi => new ProductImageDto
                            {
                                Id = pi.Id,
                                ImageUrl = $"/Uploads/{pi.ImageUrl}",
                                ShowCase = pi.Showcase ?? false
                            }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (warehouseData == null)
            {
                return await Result<List<GetAllProductsDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            return Result<List<GetAllProductsDto>>.Success(warehouseData.Products, "Ürünler başarıyla getirildi.");
        }
    }
}
