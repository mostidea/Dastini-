using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Payments
{
    public interface IPaymentCardService
    {
        Task<Result<Guid>> AddAsync(PaymentCard address);
    }

    public class PaymentCardService : IPaymentCardService
    {
        private readonly IUnitOfWork _UnitOfWork;
        public PaymentCardService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
        public async Task<Result<Guid>> AddAsync(PaymentCard address)
        {
            await _UnitOfWork.Repository<PaymentCard>().AddAsync(address);
            await _UnitOfWork.Save(new CancellationToken());
            return await Result<Guid>.SuccessAsync(Messages.Added_Success_TR);
        }

    }
}