using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class WarehouseController : Controller
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;
        private readonly ApplicationDbContext _DbContext;
        private readonly IEmailService _EmailService;
        private readonly IConfiguration _Configuration;
        private readonly ISmsService _SmsService;
        public WarehouseController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext dbContext, ISmsService smsService, IEmailService emailService, IConfiguration configuration)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
            _DbContext = dbContext;
            _SmsService = smsService;
            _EmailService = emailService;
            _Configuration = configuration;
        }



        public class WarehouseViewModel
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public string? Description { get; set; }
            public int ProductCount { get; set; }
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
                ProductCount = x.ProductCount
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
        public async Task<IActionResult> GetProductsOfWarehouse(Guid warehouseid)
        {
            var user = await _UserManager.GetUserAsync(User);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var getproducts = await _DbContext.Warehouses
     .Include(x => x.ProductStocks)
     .ThenInclude(x => x.Product)
     .Where(x => x.Id == warehouseid && (isAdmin || x.CreatedBy == Guid.Parse(user.Id)))
     .ToListAsync();
            return View(getproducts);
        }



    }
}
