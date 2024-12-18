using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IWarehouseSalesReportService
    {
        Task<Result<List<WarehouseSalesReportViewModel>>> GetWarehouseSalesReportAsync(Guid userId, bool isAdmin);
    }

    public class WarehouseSalesReportService : IWarehouseSalesReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseSalesReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<List<WarehouseSalesReportViewModel>>> GetWarehouseSalesReportAsync(Guid userId, bool isAdmin)
        {
            var query = _unitOfWork.Repository<OrderDetail>().Entities
                .Join(_unitOfWork.Repository<Order>().Entities, ordet => ordet.OrderId, ord => ord.Id,
                    (ordet, ord) => new { ordet, ord })
                .Join(_unitOfWork.Repository<Warehouse>().Entities, temp => temp.ordet.WarehouseId, wrs => wrs.Id,
                    (temp, wrs) => new { temp.ordet, temp.ord, wrs })
                .Join(_unitOfWork.Repository<Product>().Entities, temp2 => temp2.ordet.ProductId, prd => prd.Id,
                    (temp2, prd) => new
                    {
                        WarehouseName = temp2.wrs.Name,
                        ProductName = prd.Name,
                        Quantity = temp2.ordet.Quantity,
                        UnitPrice = temp2.ordet.UnitPrice,
                        SaleDate = temp2.ord.CreatedDate,
                        ProductId = prd.Id,
                        WarehouseCreatedBy = temp2.wrs.CreatedBy
                    });

            if (isAdmin)
            {
                query = query.Where(x => x.WarehouseCreatedBy == userId);
            }

            var report = await query
                .GroupBy(x => new { x.WarehouseName, x.ProductName, x.SaleDate, x.ProductId })
                .Select(g => new WarehouseSalesReportViewModel
                {
                    WarehouseName = g.Key.WarehouseName,
                    ProductName = g.Key.ProductName,
                    SaleDate = g.Key.SaleDate ?? DateTime.MinValue,
                    TotalSold = g.Sum(x => x.Quantity ?? 0),
                    TotalSalesAmount = g.Sum(x => (x.Quantity ?? 0) * (x.UnitPrice ?? 0)),
                    ImageUrl = _unitOfWork.Repository<ProductImage>().Entities
                        .Where(img => img.ProductId == g.Key.ProductId && img.Showcase == true)
                        .Select(img => $"/Uploads/{img.ImageUrl}")
                        .FirstOrDefault() ?? "/images/default-product.png"
                })
                .OrderBy(x => x.WarehouseName)
                .ThenBy(x => x.SaleDate)
                .ToListAsync();

            if (!report.Any())
            {
                return await Result<List<WarehouseSalesReportViewModel>>.FailureAsync(Messages.Data_Not_Found_TR);
            }

            return await Result<List<WarehouseSalesReportViewModel>>.SuccessAsync(report, Messages.Data_Listed);
        }
    }
}
