using AutoMapper;
using Shift_System.Application.Common.Mappings;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Products.Queries
{
    public class ProductImageDto
    {
        public Guid Id { get; set; }
        public string? ImageUrl { get; set; }
        public bool ShowCase { get; set; }
    }
    public class WarehouseStockDto
    {
        public string? WarehouseName { get; set; } // Depo adı
        public int Quantity { get; set; } // Stok miktarı
    }

    public class GetAllProductsDto : IMapFrom<Product>
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Stock { get; set; }
        public float Price { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
        public Guid Id { get; set; }
        public Guid SubCategoryId { get; set; }
        public List<ProductImageDto> ProductImages { get; set; } = new List<ProductImageDto>();

        // Yeni eklenen liste
        public List<WarehouseStockDto> WarehouseStocks { get; set; } = new List<WarehouseStockDto>();

        public void Mapping(Profile profile)
        {
            profile.CreateMap<Product, GetAllProductsDto>()
                .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src =>
                    src.ProductImages
                        .Where(pi => pi.IsDeleted != true)
                        .Select(pi => new ProductImageDto
                        {
                            ShowCase = pi.Showcase ?? false,
                            Id = pi.Id,
                            ImageUrl = $"/Uploads/{pi.ImageUrl}"
                        })
                ))
                .ForMember(dest => dest.WarehouseStocks, opt => opt.MapFrom(src =>
                    src.ProductStocks.Select(ps => new WarehouseStockDto
                    {
                        WarehouseName = ps.Warehouse != null ? ps.Warehouse.Name : "Unknown",
                        Quantity = ps.Quantity
                    })
                ));
        }
    }
}



//public List<ICollection> ProductImages { get; set; } = new List<ICollection>();
//public void Mapping(Profile profile)
//{
//    profile.CreateMap<Product, GetAllProductsDto>();
//    //.ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages.Select(pi => pi.ImageUrl)));
//}

