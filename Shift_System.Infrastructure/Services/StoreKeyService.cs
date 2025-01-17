using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Infrastructure.Services
{
    public class StoreKeyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StoreKeyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> ValidateStoreAsync(Guid storeId, string storeKey)
        {
            var store = await _unitOfWork.Repository<StoresLicence>()
                .Entities.FirstOrDefaultAsync(x => x.Id == storeId && x.LicenceKey == storeKey && x.Status == true);
            if (store == null)
            {
                return new ServiceResult(false, "Geçersiz StoreId veya ApiKey.");
            }
            return new ServiceResult(true, "Doğrulama başarılı.");
        }


        public class ServiceResult
        {
            public bool Success { get; }
            public string Message { get; }

            public ServiceResult(bool success, string message)
            {
                Success = success;
                Message = message;
            }
        }
    }
}