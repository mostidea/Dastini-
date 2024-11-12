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
    public record GetAllProductsQuery : IRequest<Result<List<GetAllProductsDto>>>;

    internal class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, Result<List<GetAllProductsDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly string _baseUrl;

        public GetAllProductsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _baseUrl = configuration["BaseUIUrl"]; // appsettings.json dosyasından BaseApiUrl değerini alıyoruz
        }

        public async Task<Result<List<GetAllProductsDto>>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Repository<Product>()
                .Entities
                //.Include(p => p.ProductImages) // ProductImages ilişkisini dahil ediyoruz
                .ProjectTo<GetAllProductsDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            // Eğer ürün listesi boşsa "Kayıt bulunamadı" mesajı döndür
            if (products == null || !products.Any())
            {
                return await Result<List<GetAllProductsDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            // ProductImages'i tam URL ile güncelle
            foreach (var product in products)
            {
                product.ProductImages = product.ProductImages
                    .Select(image => new ProductImageDto
                    {
                        //Showcase = image.Showcase,
                        Id = image.Id, // Mevcut Id'yi koruyoruz
                        ImageUrl = $"{_baseUrl}{image.ImageUrl}" // Base URL ile tam URL oluşturuyoruz
                    })
                    .ToList();
            }

            return await Result<List<GetAllProductsDto>>.SuccessAsync(products, Messages.Data_Listed);
        }
    }
}
