using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces.Repositories
{
    public interface ICargoRepository
    {
        Task<Cargo> GetByCodeAsync(string code);
    }
}
