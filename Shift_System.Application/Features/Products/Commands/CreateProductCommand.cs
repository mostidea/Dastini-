using MediatR;
using Microsoft.AspNetCore.Http;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Extensions;
using Shift_System.Application.Features.Products.Events;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Commands
{
    public record CreateProductCommand : IRequest<Result<Guid>>, IMapFrom<Product>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid SubCategoryId { get; set; }
        public Guid BrandId { get; set; }
        public List<ProductVariantDto>? Variants { get; set; } = new List<ProductVariantDto>();

        public List<IFormFile>? ImageUrls { get; set; } = new List<IFormFile>();
    }
    public record ProductVariantDto
    {
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Stock { get; set; }
        public float Price { get; set; }
    }
    internal class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp", ".svg", ".ico" };
        private const int MaxImageCount = 8; // Maksimum resim sayısı

        public CreateProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            // Alt kategori kontrolü
            var subCategoryExists = _unitOfWork.Repository<SubCategory>().Entities.Any(x => x.Id == command.SubCategoryId);
            if (!subCategoryExists)
            {
                return Result<Guid>.Failure(Messages.Invalid_ID_TR);
            }

            var brandExists = _unitOfWork.Repository<Brand>().Entities.Any(x => x.Id == command.BrandId);
            if (!brandExists)
            {
                return Result<Guid>.Failure(Messages.Invalid_ID_TR);
            }

            // Ürün adı kontrolü
            var productNameExists = _unitOfWork.Repository<Product>().Entities.Any(x => x.Name == command.Name && x.IsDeleted != true);
            if (productNameExists)
            {
                return Result<Guid>.Failure(Messages.Data_Already_Exists);
            }

            string barcodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "Barcodes");
            string qrCodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "QRCodes");

            Directory.CreateDirectory(barcodeFolderPath);
            Directory.CreateDirectory(qrCodeFolderPath);

            string barcodeValue = BarcodeHelper.GenerateEAN13Barcode();
            string barcodeFileName = BarcodeHelper.GenerateBarcode(barcodeValue, barcodeFolderPath);
            string qrCodeFileName = QRCodeHelper.GenerateQRCode($"Product: {command.Name}", qrCodeFolderPath);

            // 🔹 Varyant için ürün kodu üretme fonksiyonu
            string GenerateVariantCode(string productName, string size, string color)
            {
                string consonants = "bcçdfgğhjklmnprsştvyzBCÇDFGĞHJKLMNPRSŞTVYZ";
                string productBase = new string(productName.Where(c => consonants.Contains(c)).ToArray());

                if (string.IsNullOrEmpty(productBase))
                {
                    productBase = productName.Length > 3 ? productName.Substring(0, 3) : productName;
                }

                // 🔹 Ürün koduna Beden ve Renk ekleyelim
                string sizePart = !string.IsNullOrEmpty(size) ? size.Substring(0, Math.Min(2, size.Length)).ToUpper() : "XX";
                string colorPart = !string.IsNullOrEmpty(color) ? color.Substring(0, Math.Min(2, color.Length)).ToUpper() : "XX";

                return $"{productBase.ToUpper()}-{sizePart}{colorPart}-{new Random().Next(100, 999)}";
            }

            // Ürün oluşturma
            var product = new Product
            {
                Name = command.Name,
                Description = command.Description,
                SubCategoryId = command.SubCategoryId,
                BrandId = command.BrandId,
            };
            await _unitOfWork.Repository<Product>().AddAsync(product);

            //// Varyantları ekle
            //if (command.Variants != null && command.Variants.Any())
            //{
            foreach (var variant in command.Variants)
            {

                // 📌 Her varyant için ayrı barkod ve QR kod oluştur
                string variantBarcode = BarcodeHelper.GenerateEAN13Barcode();
                string variantBarcodeImage = BarcodeHelper.GenerateBarcode(variantBarcode, barcodeFolderPath);
                string variantQRCode = $"Product: {command.Name}, Size: {variant.Size}, Color: {variant.Color}";
                string variantQRCodeImage = QRCodeHelper.GenerateQRCode(variantQRCode, qrCodeFolderPath);
                string variantCode = GenerateVariantCode(command.Name, variant.Size, variant.Color);

                var productVariant = new ProductVariant
                {
                    ProductId = product.Id,
                    Size = variant.Size,
                    Color = variant.Color,
                    Stock = variant.Stock,
                    Price = variant.Price,
                    // 📌 Varyanta özel ÜRÜN KODU, Barkod ve QR kod bilgisi ekle
                    Code = variantCode,
                    // 📌 Varyanta özel barkod ve QR kod bilgisi ekle
                    Barcode = variantBarcode,
                    BarcodeImage = variantBarcodeImage,

                    QRCode = variantQRCode,
                    QRCodeImage = variantQRCodeImage
                };

                await _unitOfWork.Repository<ProductVariant>().AddAsync(productVariant);
            }
            //}

            // Mevcut resim sayısını kontrol etme (sadece IsDeleted == false olanları sayar)
            int existingImageCount = _unitOfWork.Repository<ProductImage>().Entities
                .Count(x => x.ProductId == product.Id && x.IsDeleted != true);
            int remainingImageSlots = MaxImageCount - existingImageCount;

            if (command.ImageUrls != null && command.ImageUrls.Any())
            {
                if (command.ImageUrls.Count > remainingImageSlots)
                {
                    return Result<Guid>.Failure($"Toplam resim sayısı en fazla '{MaxImageCount}' olabilir. Kalan hak : {remainingImageSlots}");
                }

                var uploadFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "ProductImages");

                Directory.CreateDirectory(uploadFolderPath);

                foreach (var imageFile in command.ImageUrls)
                {
                    var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                    if (!AllowedImageExtensions.Contains(fileExtension))
                    {
                        continue; // Resim formatında olmayan dosyalar atlanır
                    }

                    var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
                    var filePath = Path.Combine(uploadFolderPath, uniqueFileName);

                    try
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream, cancellationToken);
                        }

                        bool isShowcase = command.ImageUrls.Count == 1;
                        var productImage = new ProductImage
                        {
                            Showcase = isShowcase, // Showcase yalnızca bir resim varsa true olacak
                            ProductId = product.Id,
                            ImageUrl = uniqueFileName,
                        };
                        await _unitOfWork.Repository<ProductImage>().AddAsync(productImage);
                    }
                    catch (Exception ex)
                    {
                        // Dosya işlenirken bir hata oluşursa, hata mesajı loglanabilir veya gösterilebilir.
                        Console.WriteLine($"Dosya işlenirken hata oluştu: {ex.Message}");
                        throw new Exception(Messages.Unexpected_Error_TR, ex); // İç istisna bilgisi eklenmiş olur
                    }
                }
            }

            product.AddDomainEvent(new ProductCreatedEvent(product));
            await _unitOfWork.Save(cancellationToken);

            return Result<Guid>.Success(product.Id, Messages.Added_Success_TR);
        }
    }
}
