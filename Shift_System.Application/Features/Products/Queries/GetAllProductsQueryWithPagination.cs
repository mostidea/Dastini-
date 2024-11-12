using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.Extensions;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Queries
{
    public record GetAllProductsQueryWithPagination : IRequest<PaginatedResult<GetAllProductsDto>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public GetAllProductsQueryWithPagination() { }

        public GetAllProductsQueryWithPagination(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
    }

    internal class GetAllProductsQueryWithPaginationHandler : IRequestHandler<GetAllProductsQueryWithPagination, PaginatedResult<GetAllProductsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly string _baseUrl;

        public GetAllProductsQueryWithPaginationHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _baseUrl = configuration["BaseUIUrl"]; // appsettings.json dosyasından BaseUIUrl değerini alıyoruz
        }

        public async Task<PaginatedResult<GetAllProductsDto>> Handle(GetAllProductsQueryWithPagination query, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Repository<Product>().Entities
                .OrderBy(x => x.CreatedDate)
                .ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(query.PageNumber, query.PageSize, cancellationToken);

            // ProductImages'i tam URL ile güncelle
            // ProductImages'i tam URL ile güncelle
            foreach (var product in products.Data)
            {
                product.ProductImages = product.ProductImages
                    .Select(image => new ProductImageDto
                    {
                        Id = image.Id, // Mevcut Id'yi koruyoruz
                        ImageUrl = $"{_baseUrl}{image.ImageUrl}" // Base URL ile tam URL oluşturuyoruz
                    })
                    .ToList();
            }

            return PaginatedResult<GetAllProductsDto>.SuccessAsync(
                products.Data,
                products.TotalCount,
                products.CurrentPage,
                products.PageSize,
                Messages.Data_Listed
            );
        }
    }
}
