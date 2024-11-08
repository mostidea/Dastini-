using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Shift_System.Application.Features.Products.Events;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Commands
{
    public record DeleteProductCommand : IRequest<Result<Guid>>
    {
        public Guid Id { get; set; }
        [BindNever]
        public Guid? UserId { get; set; }
    }

    internal class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(command.Id);
            if (product == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            // Ürünün Status ve IsDeleted alanlarını güncelle
            product.Status = false;
            product.IsDeleted = true;
            product.UpdatedDate = DateTime.Now;
            product.UpdatedBy = command.UserId;
            await _unitOfWork.Repository<Product>().UpdateAsync(product);

            // Ürüne ait görselleri al
            var productImages = _unitOfWork.Repository<ProductImage>().Entities.Where(pi => pi.ProductId == product.Id).ToList();

            foreach (var image in productImages)
            {
                //Fiziksel dosyayı klasörden sil
                var baseDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).FullName;
                var filePath = Path.Combine(baseDirectory, "Shift_System_UI", "wwwroot", "Uploads", image.ImageUrl);

                if (File.Exists(filePath))
                {
                    try
                    {
                        File.Delete(filePath);
                    }
                    catch (Exception ex)
                    {
                        // Dosya silme işlemi başarısız olursa loglama yapılabilir
                        Console.WriteLine($"Dosya silinirken hata oluştu: {ex.Message}");
                    }
                }

                // Görsellerin Status ve IsDeleted alanlarını güncelle
                image.Status = false;
                image.IsDeleted = true;
                image.ImageUrl = ".";
                image.UpdatedDate = DateTime.Now;
                image.UpdatedBy = command.UserId;
                await _unitOfWork.Repository<ProductImage>().UpdateAsync(image);
            }

            // Domain event ekle ve değişiklikleri kaydet
            product.AddDomainEvent(new ProductDeleteEvent(product));
            await _unitOfWork.Save(cancellationToken);

            return await Result<Guid>.SuccessAsync(product.Id, Messages.Deleted_Success_TR);
        }
    }
}
