using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IBannerService
    {
        Task<Result<List<Banner>>> GetBannerListAsync();
    }

    public class BannerService : IBannerService
    {
        private readonly IGenericRepository<Banner> _Repository;

        public BannerService(IGenericRepository<Banner> repository)
        {
            _Repository = repository;
        }

        public async Task<Result<List<Banner>>> GetBannerListAsync()
        {
            var _result = await _Repository.Entities.ToListAsync();
            return await Result<List<Banner>>.SuccessAsync(_result, Messages.Data_Listed);
        }

    }
}
