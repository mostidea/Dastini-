using MediatR;
using Microsoft.AspNetCore.Http;
using Shift_System.Application.Features.Products.Events;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Commands
{
  public record UpdateProductsCommand : IRequest<Result<Guid>>
  {
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public float Price { get; set; }
    public int Discount { get; set; }
    public Guid SubCategoryId { get; set; }
    public List<IFormFile>? ImageUrls { get; set; } = new List<IFormFile>();
  }

  internal class UpdateProductsCommandHandler : IRequestHandler<UpdateProductsCommand, Result<Guid>>
  {
    private readonly IUnitOfWork _unitOfWork;
    private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp", ".svg", ".ico" };
    private const int MaxImageCount = 8; // Maksimum resim sayısı

    public UpdateProductsCommandHandler(IUnitOfWork unitOfWork)
    {
      _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(UpdateProductsCommand command, CancellationToken cancellationToken)
    {
      var _products = await _unitOfWork.Repository<Product>().GetByIdAsync(command.Id);
      if (_products != null)
      {
        _products.Name = command.Name;
        _products.Description = command.Description;
        _products.SubCategoryId = command.SubCategoryId;
        _products.Discount = command.Discount;
        var subCategoryExists = _unitOfWork.Repository<SubCategory>().Entities.Any(x => x.Id == command.SubCategoryId);
        if (!subCategoryExists)
        {
          return Result<Guid>.Failure(Messages.Invalid_ID_TR);
        }

        int existingImageCount = _unitOfWork.Repository<ProductImage>().Entities.Count(x => x.ProductId == _products.Id && x.IsDeleted != true);
        int remainingImageSlots = MaxImageCount - existingImageCount;

        if (command.ImageUrls != null && command.ImageUrls.Count > remainingImageSlots)
        {
          return Result<Guid>.Failure($"Toplam resim sayısı en fazla '{MaxImageCount}' olabilir. Kalan hak : {remainingImageSlots}");
        }

        if (command.ImageUrls != null && command.ImageUrls.Any())
        {

          var uploadFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "ProductImages");

          Directory.CreateDirectory(uploadFolderPath);

          foreach (var imageFile in command.ImageUrls)
          {
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(fileExtension))
            {
              continue;
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
            var filePath = Path.Combine(uploadFolderPath, uniqueFileName);

            try
            {
              using (var stream = new FileStream(filePath, FileMode.Create))
              {
                await imageFile.CopyToAsync(stream, cancellationToken);
              }

              var productImage = new ProductImage
              {
                ProductId = _products.Id,
                ImageUrl = uniqueFileName,
                CreatedDate = DateTime.Now
              };
              await _unitOfWork.Repository<ProductImage>().AddAsync(productImage);
            }
            catch (Exception ex)
            {
              Console.WriteLine($"Dosya işlenirken hata oluştu: {ex.Message}");
              throw new Exception(Messages.Unexpected_Error_TR, ex);
            }
          }
        }

        await _unitOfWork.Repository<Product>().UpdateAsync(_products);
        _products.AddDomainEvent(new ProductUpdatedEvent(_products));
        await _unitOfWork.Save(cancellationToken);

        return await Result<Guid>.SuccessAsync(_products.Id, Messages.Updated_Success_TR);
      }
      else
      {
        return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
      }
    }
  }
}
