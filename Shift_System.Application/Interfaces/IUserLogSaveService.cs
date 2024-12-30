using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IUserLogSaveService
    {
        Task<Result<Guid>> SaveLog(UserLog userLog);
    }

    public class UserLogSaveService : IUserLogSaveService
    {
        private readonly IUnitOfWork _UnitOfWork;
        public UserLogSaveService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> SaveLog(UserLog _userLog)
        {
            var userlog = new UserLog()
            {
                UserId = _userLog.UserId,
                OperationTypeId = _userLog.OperationTypeId,
                CreatedDate = DateTime.Now
            };
            await _UnitOfWork.Repository<UserLog>().AddAsync(userlog);
            await _UnitOfWork.Save(new CancellationToken());
            return await Result<Guid>.SuccessAsync(Messages.Added_Success_TR);
        }
    }

}
