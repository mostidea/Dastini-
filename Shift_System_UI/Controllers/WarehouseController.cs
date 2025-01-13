using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class WarehouseController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public WarehouseController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddWarehouse(WarehouseAddModel _warehouse)
        {
            var warehouse = new Warehouse
            {
                UserId = _warehouse.UserId,
                Name = _warehouse.Name,
                Description = _warehouse.Description,
            };
            await _DbContext.Warehouses.AddAsync(warehouse);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Added_Success_TR });
        }

        //[HttpGet]
        //public IActionResult DeleteStore()
        //{

        //    return Json();
        //}

    }
}