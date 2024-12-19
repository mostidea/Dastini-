using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Queries
{
    public record GetAllProductsQuery : IRequest<Result<List<GetAllProductsDto>>>
    {
        public Guid UserId { get; set; }
        public bool IsSuperAdmin { get; set; }
    }

    internal class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<List<GetAllProductsDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly string _baseUrl;

        public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _baseUrl = configuration["BaseUIUrl"];
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
        {
            var productsQuery = _unitOfWork.Repository<Product>().Entities
                .Include(p => p.ProductStocks) // Stok bilgilerini yükle
                    .ThenInclude(ps => ps.Warehouse) // İlgili depoları yükle
                .Include(p => p.ProductImages).AsQueryable(); // Görselleri yükle

            if (!query.IsSuperAdmin)
            {
                productsQuery = productsQuery.Where(x => x.CreatedBy == query.UserId);
            }

            var products = await productsQuery
                .ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (products == null || !products.Any())
            {
                return await Result<List<GetAllProductsDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            foreach (var product in products)
            {
                product.ProductImages = product.ProductImages
                    .Select(image => new ProductImageDto
                    {
                        ShowCase = image.ShowCase,
                        Id = image.Id,
                        ImageUrl = $"{_baseUrl}{image.ImageUrl}"
                    })
                    .ToList();
            }

            return await Result<List<GetAllProductsDto>>.SuccessAsync(products, Messages.Data_Listed);
        }

    }
}
