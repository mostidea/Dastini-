using MediatR;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Commands
{
    public record DeleteProductImageCommand(Guid ProductImageId) : IRequest<Result<Guid>>;

    internal class DeleteProductImageCommandHandler : IRequestHandler<DeleteProductImageCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductImageCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(DeleteProductImageCommand command, CancellationToken cancellationToken)
        {
            var productImage = await _unitOfWork.Repository<ProductImage>().GetByIdAsync(command.ProductImageId);

            if (productImage == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            // Dosya yolu oluşturma
            //var uploadFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads");
            var uploadFolderPath = Path.Combine(
       Directory.GetParent(Directory.GetCurrentDirectory()).FullName,
       "Shift_System_UI",
       "wwwroot",
       "Uploads",
       "ProductImages" // Alt klasör adı
   );

            var filePath = Path.Combine(uploadFolderPath, productImage.ImageUrl);

            // Dosyayı silme
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (Exception ex)
                {
                    // Dosya silme hatası durumunda loglama veya istisna
                    Console.WriteLine($"Dosya silinirken hata oluştu: {ex.Message}");
                    return await Result<Guid>.FailureAsync(Messages.Unexpected_Error_TR);
                }
            }

            // ProductImage kaydının status alanını güncelleme
            productImage.Status = false; // Status alanını pasif (silinmiş gibi) yapmak için false olarak işaretlenir
            productImage.IsDeleted = true;
            productImage.UpdatedDate = DateTime.Now;

            await _unitOfWork.Repository<ProductImage>().UpdateAsync(productImage);
            await _unitOfWork.Save(cancellationToken);

            return await Result<Guid>.SuccessAsync(productImage.Id, Messages.Deleted_Success_TR);
        }
    }
}
