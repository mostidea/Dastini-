using System.Linq.Expressions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces
{
  public interface IBrandService
  {
    Task<(List<Brand> Brands, int TotalItems, int TotalPages, int CurrentPage)> GetBrandsAsync(BrandFilterDto filter);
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

    public async Task<(List<Brand> Brands, int TotalItems, int TotalPages, int CurrentPage)> GetBrandsAsync(BrandFilterDto filter)
    {
      var query = _UnitOfWork.Repository<Brand>().Entities.AsQueryable();

      // 🔎 Filtreleme (Arama)
      if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
      {
        query = query.Where(b => b.Name.Contains(filter.SearchQuery));
      }

      // 📊 Sıralama
      var sortingColumns = new Dictionary<string, Expression<Func<Brand, object>>>
            {
                { "Name", b => b.Name },
                { "Status", b => b.Status }
            };

      if (!sortingColumns.ContainsKey(filter.SortColumn))
      {
        filter.SortColumn = "Name";
      }

      query = filter.SortOrder.ToLower() == "asc"
          ? query.OrderBy(sortingColumns[filter.SortColumn])
          : query.OrderByDescending(sortingColumns[filter.SortColumn]);

      // 📌 Sayfalama
      int totalItems = await query.CountAsync();
      int totalPages = (int)Math.Ceiling((double)totalItems / filter.PageSize);
      var brands = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();

      return (brands, totalItems, totalPages, filter.Page);
    }
  }
}
