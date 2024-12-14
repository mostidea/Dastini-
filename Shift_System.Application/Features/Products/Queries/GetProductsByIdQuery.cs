using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Queries
{
    public record GetProductsByIdQuery : IRequest<Result<List<GetAllProductsDto>>>
    {
        public Guid Id { get; set; }
        [BindNever]
        public Guid? UserId { get; set; }
        public bool IsMarket { get; set; }
        public bool IsSuperAdmin { get; set; } // Yeni Özellik
    }

    internal class GetProductsByIdQueryHandler : IRequestHandler<GetProductsByIdQuery, Result<List<GetAllProductsDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly string _baseUrl;

        public GetProductsByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _baseUrl = configuration["BaseUIUrl"];
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetProductsByIdQuery query, CancellationToken cancellationToken)
        {
            var productsQuery = _unitOfWork.Repository<Product>().Entities.Where(p => p.Id == query.Id);

            if (!query.IsMarket && !query.IsSuperAdmin)
            {
                // SuperAdmin değilse CreatedBy filtresi eklenir
                productsQuery = productsQuery.Where(p => p.CreatedBy == query.UserId);
            }

            var _products = await productsQuery
                .ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (_products == null || !_products.Any())
            {
                return await Result<List<GetAllProductsDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            foreach (var product in _products)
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

            return await Result<List<GetAllProductsDto>>.SuccessAsync(_products, Messages.Data_Fetched);
        }
    }

}