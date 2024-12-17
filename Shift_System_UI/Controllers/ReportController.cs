using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System_UI.Models;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class ReportController : Controller
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly IMapper _Mapper;
        private readonly IMediator _Mediator;
        private readonly ApplicationDbContext _DbContext;

        public ReportController(UserManager<AppUser> userManager, ApplicationDbContext dbContext, IMediator mediator, IMapper mapper)
        {
            _UserManager = userManager;
            _DbContext = dbContext;
            _Mediator = mediator;
            _Mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _UserManager.GetUserAsync(User);
            var userId = Guid.Parse(user.Id);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");

            var query = _DbContext.OrderDetails
                .Join(_DbContext.Orders, ordet => ordet.OrderId, ord => ord.Id,
                    (ordet, ord) => new { ordet, ord })
                .Join(_DbContext.Warehouses, temp => temp.ordet.WarehouseId, wrs => wrs.Id,
                    (temp, wrs) => new { temp.ordet, temp.ord, wrs })
                .Join(_DbContext.Products, temp2 => temp2.ordet.ProductId, prd => prd.Id,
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

            // Admin kontrolü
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
                    SaleDate = g.Key.SaleDate.Value,
                    TotalSold = g.Sum(x => x.Quantity.Value),
                    TotalSalesAmount = g.Sum(x => x.Quantity.Value * x.UnitPrice.Value),
                    ImageUrl = _DbContext.ProductImages
                        .Where(img => img.ProductId == g.Key.ProductId && img.Showcase == true)
                        .Select(img => $"/Uploads/{img.ImageUrl}")
                        .FirstOrDefault() ?? "/images/default-product.png"
                })
                .OrderBy(x => x.WarehouseName)
                .ThenBy(x => x.SaleDate)
                .ToListAsync();

            return View(report);
        }


    }
}
