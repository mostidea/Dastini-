using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Extensions;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Data;

namespace Shift_System.Application.Interfaces
{
	public class ImportProductDto
	{
		public IFormFile ExcelFile { get; set; }
	}

	public interface IProductService
	{
		Task<Result<Guid>> ImportProductsFromExcel(ImportProductDto dto);
	}

	public class ProductService : IProductService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly string barcodeFolderPath;
		private readonly string qrCodeFolderPath;

		public ProductService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
			barcodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "Barcodes");
			qrCodeFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "QRCodes");

			Directory.CreateDirectory(barcodeFolderPath);
			Directory.CreateDirectory(qrCodeFolderPath);
		}

		public async Task<Result<Guid>> ImportProductsFromExcel(ImportProductDto dto)
		{
			if (dto.ExcelFile == null || dto.ExcelFile.Length == 0)
				return Result<Guid>.Failure("Excel dosyası yüklenmelidir!");

			var allowedExtensions = new List<string> { ".xls", ".xlsx" };
			var fileExtension = Path.GetExtension(dto.ExcelFile.FileName).ToLowerInvariant();

			if (!allowedExtensions.Contains(fileExtension))
				return Result<Guid>.Failure("Geçersiz dosya formatı! Sadece .xls ve .xlsx desteklenmektedir.");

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
				var subCategoryName = Guid.Parse(row[2].ToString());
				var size = row[3]?.ToString()?.Trim();
				var color = row[4]?.ToString()?.Trim();
				int stock;
				if (!int.TryParse(row[5]?.ToString(), out stock))
				{
					return Result<Guid>.Failure($"'{productName}' için stok değeri geçersiz! Lütfen sayısal bir değer girin.");
				}

				var price = Convert.ToSingle(row[6]);

				if (string.IsNullOrEmpty(productName))
					continue;

				var subCategory = await _unitOfWork.Repository<SubCategory>()
					.Entities.FirstOrDefaultAsync(x => x.Id == subCategoryName);

				if (subCategory == null)
					return Result<Guid>.Failure($"'{subCategoryName}' adlı alt kategori bulunamadı!");

				var existingProduct = await _unitOfWork.Repository<Product>()
					.Entities.FirstOrDefaultAsync(x => x.Name == productName && x.SubCategoryId == subCategory.Id);

				if (existingProduct == null)
				{
					existingProduct = new Product
					{
						Name = productName,
						Description = description,
						SubCategoryId = subCategory.Id,
					};

					await _unitOfWork.Repository<Product>().AddAsync(existingProduct);
					await _unitOfWork.Save(new CancellationToken());

					addedProductIds.Add(existingProduct.Id);
				}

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
					QRCodeImage = qrCodeImage
				};

				await _unitOfWork.Repository<ProductVariant>().AddAsync(variant);
			}

			await _unitOfWork.Save(new CancellationToken());

			return Result<Guid>.Success(Guid.NewGuid(), $"{addedProductIds.Count} ürün başarıyla eklendi.");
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
	}
}