using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public StoreController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _DbContext.Stores.Include(x => x.AppUser).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> AddWarehouse(StoreAddModel _warehouse)
        {
            var warehouse = new Store
            {
                UserId = _warehouse.UserId,
                Name = _warehouse.Name,
                Description = _warehouse.Description,
            };
            await _DbContext.Stores.AddAsync(warehouse);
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