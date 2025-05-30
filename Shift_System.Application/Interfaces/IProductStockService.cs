using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces
{

  public interface IProductStockService
  {
    Task<(List<ProductStockOfStore> Data, int TotalPages, int CurrentPage)> ProductsOfStoreAsync(Guid? id, string userId, int page, string searchProductName, int pageSize, string sortColumn, string sortOrder);
  }

  public class ProductStockService : IProductStockService
  {
    private readonly IUnitOfWork _UnitOfWork;

    public ProductStockService(IUnitOfWork unitOfWork)
    {
      _UnitOfWork = unitOfWork;
    }

    public async Task<(List<ProductStockOfStore> Data, int TotalPages, int CurrentPage)> ProductsOfStoreAsync(Guid? id, string userId, int page, string searchProductName, int pageSize, string sortColumn, string sortOrder)
    {
      if (!id.HasValue)
      {
        id = await _UnitOfWork.Repository<Store>().Entities
            .Where(s => s.UserId == userId)
            .Select(s => s.Id)
            .FirstOrDefaultAsync();
      }

      var query = _UnitOfWork.Repository<ProductStockOfStore>().Entities
          .Where(x => x.StoreId == id.Value)
          .Include(x => x.Product)
              .ThenInclude(p => p.ProductImages)
          .Include(x => x.Product)
              .ThenInclude(p => p.SubCategory)
          .Include(x => x.Product)
              .ThenInclude(p => p.ProductVariants)
          .Select(x => new ProductStockOfStore
          {
            Id = x.Id,
            Quantity = x.Quantity,
            ProductVariantId = x.ProductVariantId,
            Product = new Product
            {
              Name = x.Product.Name,
              SubCategory = new SubCategory
              {
                Name = x.Product.SubCategory.Name
              },
              ProductImages = x.Product.ProductImages
                      .Where(pi => pi.Showcase == true)
                      .Select(pi => new ProductImage
                      {
                        ImageUrl = pi.ImageUrl,
                        Showcase = pi.Showcase
                      }).ToList(),
              ProductVariants = x.Product.ProductVariants
                      .Where(pv => pv.Id == x.ProductVariantId)
                      .Select(pv => new ProductVariant
                      {
                        Id = pv.Id,
                        Code = pv.Code,
                        Color = pv.Color,
                        Size = pv.Size
                      }).ToList()
            }
          });

      if (!string.IsNullOrWhiteSpace(searchProductName))
      {
        query = query.Where(x =>
            x.Product.Name.Contains(searchProductName) ||
            x.Product.ProductVariants.Any(v => v.Code.Contains(searchProductName)));
      }

      // Sıralama
      query = sortColumn switch
      {
        "ProductName" => sortOrder == "asc" ? query.OrderBy(x => x.Product.Name) : query.OrderByDescending(x => x.Product.Name),
        "ProductCode" => sortOrder == "asc"
            ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault().Code)
            : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault().Code),
        "SubCategory" => sortOrder == "asc"
            ? query.OrderBy(x => x.Product.SubCategory.Name)
            : query.OrderByDescending(x => x.Product.SubCategory.Name),
        "Color" => sortOrder == "asc"
            ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault().Color)
            : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault().Color),
        "Size" => sortOrder == "asc"
            ? query.OrderBy(x => x.Product.ProductVariants.FirstOrDefault().Size)
            : query.OrderByDescending(x => x.Product.ProductVariants.FirstOrDefault().Size),
        "Stock" => sortOrder == "asc"
            ? query.OrderBy(x => x.Quantity)
            : query.OrderByDescending(x => x.Quantity),
        _ => sortOrder == "asc"
            ? query.OrderBy(x => x.Product.Name)
            : query.OrderByDescending(x => x.Product.Name)
      };

      var totalItems = await query.CountAsync();
      var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
      var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      return (data, totalPages, page);
    }

  }
}
