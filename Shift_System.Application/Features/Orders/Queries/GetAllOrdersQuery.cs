using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Orders.Queries
{
    public class GetAllOrdersDto : IMapFrom<Order>
    {
        public Guid Id { get; set; }
        public string? UserId { get; set; }
        public string? Merchant_oid { get; set; }
        public decimal? TotalPrice { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool Status { get; set; }

        // Sipariş detayları
        public List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
    }

    public class OrderDetailDto : IMapFrom<OrderDetail>
    {
        public Guid ProductId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public string? ProductName { get; set; }
        public bool? Status { get; set; }

        // Ürün görselleri
        public List<ProductImageDto> ProductImages { get; set; } = new List<ProductImageDto>();

        public void Mapping(Profile profile)
        {
            profile.CreateMap<OrderDetail, OrderDetailDto>()
                   .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                   .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.Product.ProductImages
                       .Where(pi => !pi.IsDeleted != true && pi.Showcase == true)
                       .Select(pi => new ProductImageDto
                       {
                           Id = pi.Id,
                           ImageUrl = $"/Uploads/{pi.ImageUrl}"
                       })));
        }
    }

    public class ProductImageDto : IMapFrom<ProductImage>
    {
        public Guid Id { get; set; }
        public string? ImageUrl { get; set; }
        public bool Showcase { get; set; }
    }

    public record GetAllOrdersQuery : IRequest<Result<List<GetAllOrdersDto>>>
    {
        public string? UserId { get; set; }
    }

    internal class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, Result<List<GetAllOrdersDto>>>
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IMapper _Mapper;
        private readonly string _BaseUrl;

        public GetAllOrdersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _UnitOfWork = unitOfWork;
            _Mapper = mapper;
            _BaseUrl = configuration["BaseUIUrl"]; // appsettings.json dosyasından BaseApiUrl değerini alıyoruz
        }

        public async Task<Result<List<GetAllOrdersDto>>> Handle(GetAllOrdersQuery query, CancellationToken cancellationToken)
        {
            var _getorders = await _UnitOfWork.Repository<Order>()
               .Entities.Where(x => x.UserId == query.UserId).OrderByDescending(x => x.CreatedDate)
               .Include(o => o.OrderDetails)
               .ThenInclude(od => od.Product) // Sipariş detaylarını ve ürünleri dahil ediyoruz
               .ThenInclude(p => p.ProductImages) // Ürünlerin görsellerini de dahil ediyoruz
               .ProjectTo<GetAllOrdersDto>(_Mapper.ConfigurationProvider)
               .ToListAsync(cancellationToken);

            // Eğer sipariş listesi boşsa "Kayıt bulunamadı" mesajı döndür
            if (_getorders == null || !_getorders.Any())
            {
                return await Result<List<GetAllOrdersDto>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            // ProductImages'i tam URL ile güncelle
            foreach (var order in _getorders)
            {
                foreach (var detail in order.OrderDetails)
                {
                    detail.ProductImages = detail.ProductImages
                        .Select(image => new ProductImageDto
                        {
                            Id = image.Id,
                            Showcase = image.Showcase,
                            ImageUrl = $"{_BaseUrl}{image.ImageUrl}" // Tam URL'yi oluştur
                        })
                        .ToList();
                }
            }

            return await Result<List<GetAllOrdersDto>>.SuccessAsync(_getorders, Messages.Data_Listed);
        }
    }
}