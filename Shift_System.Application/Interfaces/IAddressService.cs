using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IAddressService
    {
        Task<Result<Guid>> AddAsync(Address address);
        Task<Result<Guid>> UpdateAsync(Address address);
    }

    public class AddressService : IAddressService
    {
        private readonly IUnitOfWork _UnitOfWork;
        public AddressService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
        public async Task<Result<Guid>> AddAsync(Address address)
        {
            await _UnitOfWork.Repository<Address>().AddAsync(address);
            await _UnitOfWork.Save(new CancellationToken());
            return await Result<Guid>.SuccessAsync(Messages.Added_Success_TR);
        }

        public async Task<Result<Guid>> UpdateAsync(Address address)
        {
            var _find = await _UnitOfWork.Repository<Address>().Entities.FirstOrDefaultAsync(x => x.Id == address.Id);
            if (_find == null)
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }
            else
            {
                //_find.Name = address.Name;
                _find.AddressLine1 = address.AddressLine1;
                _find.AddressLine2 = address.AddressLine2;
                _find.UpdatedDate = DateTime.Now;
                await _UnitOfWork.Repository<Address>().UpdateAsync(_find);
                await _UnitOfWork.Save(new CancellationToken());
                return await Result<Guid>.SuccessAsync(Messages.Updated_Success_TR);
            }
        }
    }
}
