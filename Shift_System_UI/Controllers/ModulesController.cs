using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class ModulesController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        public ModulesController(ApplicationDbContext dbContext)
        {
            _DbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _DbContext.ModulePackages.ToListAsync());
        }


        [HttpPost]
        public async Task<IActionResult> AddModule(AssignModuleDto moduleDto)
        {
            try
            {
                var _dto = new ModuleOfUser
                {
                    UserId = moduleDto.UserId,
                    ModulePackageId = moduleDto.ModuleId,
                };
                await _DbContext.AddAsync(moduleDto);
                await _DbContext.SaveChangesAsync();
                return Json(true);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAssign(Guid id)
        {
            try
            {
                var _dto = await _DbContext.ModuleOfUsers.FindAsync(id);
                _DbContext.ModuleOfUsers.Remove(_dto);
                await _DbContext.SaveChangesAsync();
                return Json(true);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        public class AssignModuleDto
        {
            public Guid ModuleId { get; set; }
            public string UserId { get; set; }
        }

    }
}
