using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Warehouse.Queries;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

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
            var userId = Guid.Parse(user.Id);
            var query = new GetWarehouseQuery
            {
                UserId = userId,
                IsAdmin = isAdmin
            };
            var result = await _Mediator.Send(query);
            if (!result.Succeeded)
            {
                return View("Error", result.Data);
            }
            return View(result.Data);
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
            return Json(new { success = true, message = Messages.Added_Success_TR });
        }


        [HttpGet]
        public async Task<IActionResult> ProductsOfWarehouse([FromQuery] Guid warehouseid)
        {
            var user = await _UserManager.GetUserAsync(User);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var userId = Guid.Parse(user.Id);
            var query = new GetProductsOfWarehouseQuery
            {
                WarehouseId = warehouseid,
                UserId = userId,
                IsAdmin = isAdmin
            };
            var result = await _Mediator.Send(query);
            if (!result.Succeeded)
            {
                return View("Error", result);
            }
            var warehouse = await _DbContext.Warehouses
    .Where(x => x.Id == warehouseid)
    .FirstOrDefaultAsync();
            ViewBag.WarehouseName = warehouse?.Name ?? Messages.Data_Not_Found_TR;
            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> OrdersOfWarehouse([FromQuery] Guid warehouseid)
        {
            var user = await _UserManager.GetUserAsync(User);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var userId = Guid.Parse(user.Id);
            var query = new GetOrdersOfWarehouseQuery
            {
                WarehouseId = warehouseid,
                UserId = userId,
                IsAdmin = isAdmin
            };
            var result = await _Mediator.Send(query);
            if (!result.Succeeded)
            {
                return View("Error", result);
            }
            var warehouseName = await _DbContext.Warehouses
    .Where(x => x.Id == warehouseid)
    .Select(x => x.Name)
    .FirstOrDefaultAsync();
            ViewBag.FindWarehouseName = warehouseName ?? Messages.Data_Not_Found_TR;
            return View(result.Data);
        }

    }
}