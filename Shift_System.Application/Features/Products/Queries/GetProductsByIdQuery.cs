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
    public record GetProductsByIdQuery : IRequest<Result<List<GetAllProductsDto>>>
    {
        public Guid Id { get; set; }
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
            _baseUrl = configuration["BaseUIUrl"]; // appsettings.json dosyasından BaseApiUrl değerini alıyoruz
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetProductsByIdQuery query, CancellationToken cancellationToken)
        {
            var _products = await _unitOfWork.Repository<Product>()
     .Entities.Where(p => p.Id == query.Id)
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
                        Id = image.Id, // Id'yi aynen tut
                        ImageUrl = $"{_baseUrl}{image.ImageUrl}" // Base URL ile tam yolu oluştur
                    })
                    .ToList();
            }

            return await Result<List<GetAllProductsDto>>.SuccessAsync(_products, Messages.Data_Fetched);

        }
    }
}