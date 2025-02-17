using Microsoft.AspNetCore.Http;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces
{
    public interface IBrandService
    {
        Task<bool> AddBrandAsync(IFormFile logoFile, string name);
    }

    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _UnitOfWork;
        public BrandService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
        public async Task<bool> AddBrandAsync(IFormFile logoFile, string name)
        {
            if (logoFile == null || logoFile.Length == 0 || string.IsNullOrEmpty(name))
                return false;

            string brandFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "Brands");
            if (!Directory.Exists(brandFolderPath))
            {
                Directory.CreateDirectory(brandFolderPath);
            }

            string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(logoFile.FileName)}";
            string filePath = Path.Combine(brandFolderPath, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(stream);
            }
            var newBrand = new Brand
            {
                Name = name,
                LogoUrl = uniqueFileName
            };

            await _UnitOfWork.Repository<Brand>().AddAsync(newBrand);
            await _UnitOfWork.Save(new CancellationToken());
            return true;
        }
    }
}
