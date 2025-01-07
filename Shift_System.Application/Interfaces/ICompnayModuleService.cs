using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface ICompnayModuleService
    {
        Task<Result<List<WarehouseSalesReportViewModel>>> GetWarehouseSalesReportAsync();
    }


    public class CompnayModuleService : ICompnayModuleService
    {
        public Task<Result<List<WarehouseSalesReportViewModel>>> GetWarehouseSalesReportAsync()
        {
            throw new NotImplementedException();
        }
    }

}
