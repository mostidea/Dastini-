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
    public class ProductVariantDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public int? Stock { get; set; }
        public float Price { get; set; }

        public string? BarcodeImage { get; set; } // ✅ Barkod görsel yolu
        public string? QRCodeImage { get; set; } // ✅ QR kod görsel yolu
    }

    public class GetAllProductsDto : IMapFrom<Product>
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? BarcodeImage { get; set; }
        public string? QRCodeImage { get; set; }
        public string? Description { get; set; }
        public int Stock { get; set; }
        public float Price { get; set; }
        public bool? Status { get; set; }
        public bool? IsDeleted { get; set; }
        public Guid Id { get; set; }
        public Guid SubCategoryId { get; set; }
        public List<ProductVariantDto> ProductVariants { get; set; } = new List<ProductVariantDto>();

        public List<ProductImageDto> ProductImages { get; set; } = new List<ProductImageDto>();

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
                            ImageUrl = $"/Uploads/ProductImages/{pi.ImageUrl}"
                        })
                ))
                   .ForMember(dest => dest.ProductVariants, opt => opt.MapFrom(src =>
                src.ProductVariants
                    .Select(pv => new ProductVariantDto
                    {
                        Id = pv.Id,
                        Code= pv.Code,
                        Size = pv.Size,
                        Color = pv.Color,
                        Stock = pv.Stock,
                        Price = pv.Price,
                        BarcodeImage = string.IsNullOrEmpty(pv.BarcodeImage) ? null : $"/Uploads/Barcodes/{pv.BarcodeImage}",
                        QRCodeImage = string.IsNullOrEmpty(pv.QRCodeImage) ? null : $"/Uploads/QRCodes/{pv.QRCodeImage}"
                    })
            ));
            //.ForMember(dest => dest.QRCodeImage, opt => opt.MapFrom(src =>
            //    string.IsNullOrEmpty(src.QRCodeImage)
            //        ? null
            //        : $"/Uploads/QRCodes/{src.QRCodeImage}" // QR kod dosya yolunu ayarla
            //)).ForMember(dest => dest.BarcodeImage, opt => opt.MapFrom(src =>
            //    string.IsNullOrEmpty(src.BarcodeImage)
            //        ? null
            //        : $"/Uploads/Barcodes/{src.BarcodeImage}" // BarcodeImage dosya yolunu ayarla
            //));
        }
    }
}