using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System_UI.Models;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class WarehouseController : Controller
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly IMapper _Mapper;
        private readonly IMediator _Mediator;
        private readonly ApplicationDbContext _DbContext;

        public WarehouseController(UserManager<AppUser> userManager, ApplicationDbContext dbContext, IMediator mediator, IMapper mapper)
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
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var getWarehouseQuery = _DbContext.Warehouses
    .Include(x => x.ProductStocks)
    .ThenInclude(x => x.Product)
    .Select(warehouse => new
    {
        warehouse.Id,
        warehouse.Name,
        warehouse.Description,
        ProductCount = warehouse.ProductStocks.Count(),
        OrderCount = warehouse.OrderDetails.Count(),
        CreatedBy = warehouse.CreatedBy
    })
    .AsQueryable();
            if (isAdmin)
            {
                var userId = Guid.Parse(user.Id);
                getWarehouseQuery = getWarehouseQuery.Where(x => x.CreatedBy == userId);
            }
            var warehouses = await getWarehouseQuery.ToListAsync();
            var warehouseViewModels = warehouses.Select(x => new WarehouseViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ProductCount = x.ProductCount,
                OrderCount = x.OrderCount,

            }).ToList();
            return View(warehouseViewModels);
        }


        [HttpPost]
        public async Task<IActionResult> AddWarehouse(WarehouseAddModel _warehouse)
        {
            var user = await _UserManager.GetUserAsync(User);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var warehouse = new Warehouse
            {
                Name = _warehouse.Name,
                CreatedBy = isAdmin ? Guid.Parse(user.Id) : null,
                Description = _warehouse.Description,
            };
            await _DbContext.Warehouses.AddAsync(warehouse);
            await _DbContext.SaveChangesAsync();
            return Json(true);
        }


        [HttpGet]
        public async Task<IActionResult> ProductsOfWarehouse([FromQuery] Guid warehouseid)
        {
            var urunler = await _DbContext.ProductStocks
                .Where(ps => ps.WarehouseId == warehouseid)
                .Include(ps => ps.Product)
                .Include(ps => ps.Product.ProductImages)
                .Select(ps => new GetAllProductsDto
                {
                    Id = ps.Product.Id,
                    Name = ps.Product.Name,
                    Description = ps.Product.Description,
                    Price = ps.Product.Price,
                    Status = ps.Product.Status,
                    IsDeleted = ps.Product.IsDeleted,
                    Stock = ps.Quantity,
                    ProductImages = ps.Product.ProductImages
                        .Where(pi => pi.IsDeleted != true)
                        .Select(pi => new ProductImageDto
                        {
                            Id = pi.Id,
                            ImageUrl = $"/Uploads/{pi.ImageUrl}",
                            ShowCase = pi.Showcase ?? false
                        }).ToList()
                })
                .ToListAsync();
            var getwarehoustname = await _DbContext.Warehouses
    .Where(x => x.Id == warehouseid)
    .FirstOrDefaultAsync();
            ViewBag.WarehouseName = getwarehoustname?.Name ?? "Depo İsmi Bulunamadı";
            return View(urunler);
        }


        [HttpGet]
        public async Task<IActionResult> OrdersOfWarehouse([FromQuery] Guid warehouseid)
        {
            var _Userid = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var _WarehouseControl = await _DbContext.Warehouses.Where(x => x.CreatedBy == _Userid && x.Id == warehouseid).FirstOrDefaultAsync();
            if (_WarehouseControl != null)
            {
                var getorders = await _DbContext.OrderDetails.Include(x => x.Warehouse).Include(x => x.Product).Where(x => x.WarehouseId == warehouseid).ToListAsync();
                var findwarehousename = _DbContext.Warehouses.FirstOrDefaultAsync(x => x.Id == warehouseid).Result.Name;
                ViewBag.FindWarehouseName = findwarehousename;
                return View(getorders);
            }
            else
            {
                return View();
            }

        }
    }
}