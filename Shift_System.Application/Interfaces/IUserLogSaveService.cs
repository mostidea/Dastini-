using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
  public interface IUserLogSaveService
  {
    Task<Result<Guid>> SaveLog(string _UserId, Guid _Operationtypeid);
  }

  public class UserLogSaveService : IUserLogSaveService
  {
    private readonly IUnitOfWork _UnitOfWork;
    public UserLogSaveService(IUnitOfWork unitOfWork)
    {
      _UnitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> SaveLog(string _UserId, Guid _Operationtypeid)
    {
      var userlog = new UserLog()
      {
        UserId = _UserId,
        OperationTypeId = _Operationtypeid
      };
      await _UnitOfWork.Repository<UserLog>().AddAsync(userlog);
      await _UnitOfWork.Save(new CancellationToken());
      return await Result<Guid>.SuccessAsync(Messages.Added_Success_TR);
    }
  }
}
