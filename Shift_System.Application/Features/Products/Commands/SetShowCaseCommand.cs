using MediatR;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Products.Commands
{
    public record SetShowCaseCommand(Guid ProductImageId) : IRequest<Result<Guid>>;

    internal class SetShowCaseCommandHandler : IRequestHandler<SetShowCaseCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SetShowCaseCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(SetShowCaseCommand command, CancellationToken cancellationToken)
        {
            var productImage = await _unitOfWork.Repository<ProductImage>().GetByIdAsync(command.ProductImageId);
            if (productImage == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }
            var productId = productImage.ProductId;
            var productImages = _unitOfWork.Repository<ProductImage>().Entities
                .Where(x => x.ProductId == productId);
            foreach (var image in productImages)
            {
                image.Showcase = false;
                image.UpdatedDate = DateTime.Now;
                await _unitOfWork.Repository<ProductImage>().UpdateAsync(image);
            }
            productImage.Showcase = true;
            productImage.UpdatedDate = DateTime.Now;
            await _unitOfWork.Repository<ProductImage>().UpdateAsync(productImage);
            await _unitOfWork.Save(cancellationToken);
            return await Result<Guid>.SuccessAsync(productImage.Id, Messages.Updated_Success_TR);
        }
    }
}
