using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System_UI.Models;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class CategoryController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _dbContext;

        public CategoryController(ApplicationDbContext dbContext, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var catlist = await _dbContext.Categories.ToListAsync();
            var subcatlist = await _dbContext.SubCategories.Include(x => x.Category).ToListAsync();
            var viewModel = new CategorySubCategoryViewModel
            {
                Categories = catlist,
                SubCategories = subcatlist
            };
            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> AddCategoryAjax([FromBody] Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                return Json(new { success = false, message = "Kategori adı gereklidir." });

            // Aynı isimde kategori var mı kontrol et
            var existingCategory = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Name == category.Name);
            if (existingCategory != null)
                return Json(new { success = false, message = "Bu isimde bir kategori zaten mevcut." });

            category.Id = Guid.NewGuid();
            category.CreatedDate = DateTime.Now;
            _dbContext.Categories.Add(category);
            await _dbContext.SaveChangesAsync();

            return Json(new { success = true, category });
        }

        [HttpPost]
        public async Task<IActionResult> AddSubCategoryAjax([FromBody] SubCategory subCategory)
        {
            if (string.IsNullOrWhiteSpace(subCategory.Name) || subCategory.CategoryId == Guid.Empty)
                return Json(new { success = false, message = "Alt kategori adı ve bağlı olduğu kategori gereklidir." });

            // Aynı isimde alt kategori var mı kontrol et
            var existingSubCategory = await _dbContext.SubCategories
                .FirstOrDefaultAsync(sc => sc.Name == subCategory.Name && sc.CategoryId == subCategory.CategoryId);
            if (existingSubCategory != null)
                return Json(new { success = false, message = "Bu isimde bir alt kategori zaten mevcut." });

            subCategory.Id = Guid.NewGuid();
            subCategory.CreatedDate = DateTime.Now;
            _dbContext.SubCategories.Add(subCategory);
            await _dbContext.SaveChangesAsync();

            return Json(new { success = true, subCategory });
        }

        public class StatusUpdateModel
        {
            public Guid Id { get; set; }
            public bool Status { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> ToggleCategoryStatus([FromBody] StatusUpdateModel model)
        {
            var category = await _dbContext.Categories.FindAsync(model.Id);
            if (category == null)
                return Json(new { success = false });

            category.Status = model.Status;
            await _dbContext.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleSubCategoryStatus([FromBody] StatusUpdateModel model)
        {
            var subCategory = await _dbContext.SubCategories.FindAsync(model.Id);
            if (subCategory == null)
                return Json(new { success = false });

            subCategory.Status = model.Status;
            await _dbContext.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}
