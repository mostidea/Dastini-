using System.Data;
using System.IO.Compression;
using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Extensions;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public class ImportProductDto
    {
        public IFormFile ExcelFile { get; set; }
        public IFormFile ImageZipFile { get; set; } // ✅ ZIP dosyasını alacak
    }

    public interface IProductService
    {
        Task<Result<Guid>> ImportProductsFromExcel(ImportProductDto dto);
        Task<IActionResult> AddVariant(Shift_System.Application.Features.Products.Queries.ProductVariantDto model);
    }

    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly string barcodeFolderPath;
        private readonly string qrCodeFolderPath;
        private readonly string imageUploadPath;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            barcodeFolderPath = Path.Combine("wwwroot", "Uploads", "Barcodes");
            qrCodeFolderPath = Path.Combine("wwwroot", "Uploads", "QRCodes");
            imageUploadPath = Path.Combine("wwwroot", "Uploads", "ProductImages");

            Directory.CreateDirectory(barcodeFolderPath);
            Directory.CreateDirectory(qrCodeFolderPath);
            Directory.CreateDirectory(imageUploadPath);
        }

        public async Task<Result<Guid>> ImportProductsFromExcel(ImportProductDto dto)
        {
            if (dto.ExcelFile == null || dto.ExcelFile.Length == 0)
                return Result<Guid>.Failure("Excel dosyası yüklenmelidir!");

            if (dto.ImageZipFile == null || dto.ImageZipFile.Length == 0)
                return Result<Guid>.Failure("Ürün görselleri için bir ZIP dosyası yüklemelisiniz!");

            // ✅ ZIP dosyasını aç ve resimleri ProductImages klasörüne kaydet
            var extractedImages = await ExtractImagesFromZip(dto.ImageZipFile);

            // ✅ Excel dosyasını işle
            using var stream = new MemoryStream();
            await dto.ExcelFile.CopyToAsync(stream);
            stream.Position = 0;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using var reader = ExcelReaderFactory.CreateReader(stream);

            var result = reader.AsDataSet();
            var dataTable = result.Tables[0];

            if (dataTable.Rows.Count == 0)
                return Result<Guid>.Failure("Excel dosyasında kayıt bulunamadı!");

            var addedProductIds = new List<Guid>();

            bool isFirstRow = true;
            foreach (DataRow row in dataTable.Rows)
            {
                if (isFirstRow)
                {
                    isFirstRow = false;
                    continue;
                }

                var productName = row[0]?.ToString()?.Trim();
                var description = row[1]?.ToString()?.Trim();
                var subCategoryId = Guid.Parse(row[2]?.ToString());
                var size = row[3]?.ToString()?.Trim();
                var color = row[4]?.ToString()?.Trim();
                var stock = int.TryParse(row[5]?.ToString(), out var stk) ? stk : 0;
                var price = float.TryParse(row[6]?.ToString(), out var prc) ? prc : 0;
                var imageNames = row[7]?.ToString()?.Trim().Split(';');
                var brandId = Guid.Parse(row[8]?.ToString());

                if (string.IsNullOrEmpty(productName))
                    continue;

                var subCategory = await _unitOfWork.Repository<SubCategory>()
                    .Entities.FirstOrDefaultAsync(x => x.Id == subCategoryId);

                if (subCategory == null)
                    return Result<Guid>.Failure($"Alt kategori bulunamadı: {subCategoryId}");

                var existingProduct = await _unitOfWork.Repository<Product>()
                    .Entities.FirstOrDefaultAsync(x => x.Name == productName && x.SubCategoryId == subCategory.Id);

                if (existingProduct == null)
                {
                    existingProduct = new Product
                    {
                        Name = productName,
                        Description = description,
                        SubCategoryId = subCategory.Id,
                        BrandId = brandId,
                    };

                    await _unitOfWork.Repository<Product>().AddAsync(existingProduct);
                    await _unitOfWork.Save(new CancellationToken());

                    addedProductIds.Add(existingProduct.Id);
                }

                // ✅ Varyant ve barkod/QR kodları oluştur
                string barcodeValue = BarcodeHelper.GenerateEAN13Barcode();
                string barcodeImage = BarcodeHelper.GenerateBarcode(barcodeValue, barcodeFolderPath);
                string qrCodeValue = $"Product: {productName}, Size: {size}, Color: {color}";
                string qrCodeImage = QRCodeHelper.GenerateQRCode(qrCodeValue, qrCodeFolderPath);

                var variant = new ProductVariant
                {
                    ProductId = existingProduct.Id,
                    Size = size,
                    Color = color,
                    Stock = stock,
                    Price = price,
                    Code = GenerateVariantCode(productName, size, color),
                    Barcode = barcodeValue,
                    BarcodeImage = barcodeImage,
                    QRCode = qrCodeValue,
                    QRCodeImage = qrCodeImage,
                    Status = true
                };

                await _unitOfWork.Repository<ProductVariant>().AddAsync(variant);

                // ✅ Görselleri ekle (Birden fazla görsel desteği)
                if (imageNames != null && imageNames.Length > 0)
                {
                    bool isFirstImage = true;

                    foreach (var imageName in imageNames)
                    {
                        if (extractedImages.Contains(imageName))
                        {
                            var productImage = new ProductImage
                            {
                                ProductId = existingProduct.Id,
                                ImageUrl = imageName,
                                Showcase = isFirstImage // İlk görsel showcase olacak
                            };

                            await _unitOfWork.Repository<ProductImage>().AddAsync(productImage);
                            isFirstImage = false; // İlk görsel sonrası diğerleri showcase olmasın
                        }
                    }
                }
            }

            await _unitOfWork.Save(new CancellationToken());

            return Result<Guid>.Success(Guid.NewGuid(), $"{addedProductIds.Count} ürün başarıyla eklendi.");
        }

        private async Task<HashSet<string>> ExtractImagesFromZip(IFormFile zipFile)
        {
            var extractedFiles = new HashSet<string>();
            var allowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".webp", ".gif" }; // 🔹 Daha fazla format eklendi

            using (var archive = new ZipArchive(zipFile.OpenReadStream(), ZipArchiveMode.Read))
            {
                foreach (var entry in archive.Entries)
                {
                    var fileExtension = Path.GetExtension(entry.FullName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(fileExtension)) // 🔹 Sadece desteklenen formatları kaydet
                    {
                        continue;
                    }

                    string filePath = Path.Combine(imageUploadPath, entry.Name);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        using (var entryStream = entry.Open())
                        {
                            await entryStream.CopyToAsync(fileStream);
                        }
                    }

                    extractedFiles.Add(entry.Name);
                }
            }

            return extractedFiles;
        }

        private string GenerateVariantCode(string productName, string size, string color)
        {
            string consonants = "bcçdfgğhjklmnprsştvyzBCÇDFGĞHJKLMNPRSŞTVYZ";
            string productBase = new string(productName.Where(c => consonants.Contains(c)).ToArray());

            if (string.IsNullOrEmpty(productBase))
                productBase = productName.Length > 3 ? productName.Substring(0, 3) : productName;

            string sizePart = !string.IsNullOrEmpty(size) ? size.Substring(0, Math.Min(2, size.Length)).ToUpper() : "XX";
            string colorPart = !string.IsNullOrEmpty(color) ? color.Substring(0, Math.Min(2, color.Length)).ToUpper() : "XX";

            return $"{productBase.ToUpper()}-{sizePart}{colorPart}-{new Random().Next(100, 999)}";
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>

        public async Task<IActionResult> AddVariant(ProductVariantDto model)
        {
            var product = await _unitOfWork.Repository<Product>().Entities.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (product == null)
            {
                return new JsonResult(new { succeeded = false, message = Messages.Data_Not_Found_TR });
            }
            string barcodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "Barcodes");
            string qrCodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "QRCodes");
            Directory.CreateDirectory(barcodeFolderPath);
            Directory.CreateDirectory(qrCodeFolderPath);
            string variantCode = GenerateVariantCodeSingle(product.Name, model.Size, model.Color);
            string variantBarcode = BarcodeHelper.GenerateEAN13Barcode();
            string variantBarcodeImage = BarcodeHelper.GenerateBarcode(variantBarcode, barcodeFolderPath);
            string variantQRCode = $"Product: {product.Name}, Size: {model.Size}, Color: {model.Color}";
            string variantQRCodeImage = QRCodeHelper.GenerateQRCode(variantQRCode, qrCodeFolderPath);
            var variant = new ProductVariant
            {
                ProductId = product.Id,
                Size = model.Size,
                Color = model.Color,
                Stock = model.Stock,
                Price = model.Price,
                Status = true,
                Code = variantCode,
                Barcode = variantBarcode,
                BarcodeImage = variantBarcodeImage,
                QRCode = variantQRCode,
                QRCodeImage = variantQRCodeImage
            };
            await _unitOfWork.Repository<ProductVariant>().AddAsync(variant);
            await _unitOfWork.Save(new CancellationToken());
            return new JsonResult(new { succeeded = true, message = Messages.Added_Success_TR });
        }

        private string GenerateVariantCodeSingle(string productName, string size, string color)
        {
            string consonants = "bcçdfgğhjklmnprsştvyzBCÇDFGĞHJKLMNPRSŞTVYZ";
            string productBase = new string(productName.Where(c => consonants.Contains(c)).ToArray());

            if (string.IsNullOrEmpty(productBase))
            {
                productBase = productName.Length > 3 ? productName.Substring(0, 3) : productName;
            }

            string sizePart = !string.IsNullOrEmpty(size) ? size.Substring(0, Math.Min(2, size.Length)).ToUpper() : "XX";
            string colorPart = !string.IsNullOrEmpty(color) ? color.Substring(0, Math.Min(2, color.Length)).ToUpper() : "XX";

            return $"{productBase.ToUpper()}-{sizePart}{colorPart}-{new Random().Next(100, 999)}";
        }
    }
}
