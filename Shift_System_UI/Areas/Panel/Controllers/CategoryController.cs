using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,CategoryAdmin")]
  public class CategoryController : Controller
  {
    private readonly ApplicationDbContext _DbContext;

    public CategoryController(ApplicationDbContext dbContext)
    {
      _DbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var mainCategories = await _DbContext.MainCategories.ToListAsync();
      var categories = await _DbContext.Categories.Include(c => c.MainCategory).ToListAsync();
      var subCategories = await _DbContext.SubCategories.Include(sc => sc.Category).ToListAsync();

      var viewModel = new CategorySubCategoryViewModel
      {
        MainCategories = mainCategories,
        Categories = categories,
        SubCategories = subCategories
      };

      return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> AddMainCategory([FromBody] MainCategory mainCategory)
    {
      if (string.IsNullOrWhiteSpace(mainCategory.Name))
        return Json(new { success = false, message = Messages.Required_Field_Missing_TR });

      var exists = await _DbContext.MainCategories.AnyAsync(x => x.Name == mainCategory.Name);
      if (exists)
        return Json(new { success = false, message = Messages.Data_Already_Exists });

      mainCategory.Id = Guid.NewGuid();
      mainCategory.Status = true;
      _DbContext.MainCategories.Add(mainCategory);
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory([FromBody] Category category)
    {
      if (string.IsNullOrWhiteSpace(category.Name) || category.MainCategoryId == null)
      {
        return Json(new { success = false, message = Messages.Required_Field_Missing_TR });
      }

      var existingCategory = await _DbContext.Categories.FirstOrDefaultAsync(c => c.Name == category.Name && c.MainCategoryId == category.MainCategoryId);

      if (existingCategory != null)
      {
        return Json(new { success = false, message = Messages.Data_Already_Exists });
      }

      category.Id = Guid.NewGuid();
      category.Status = true;
      _DbContext.Categories.Add(category);
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true, category });
    }

    [HttpPost]
    public async Task<IActionResult> AddSubCategory([FromBody] SubCategory subCategory)
    {
      if (string.IsNullOrWhiteSpace(subCategory.Name) || subCategory.CategoryId == Guid.Empty)
      {
        return Json(new { success = false, message = Messages.Required_Field_Missing_TR });
      }
      var existingSubCategory = await _DbContext.SubCategories.FirstOrDefaultAsync(sc => sc.Name == subCategory.Name && sc.CategoryId == subCategory.CategoryId);

      if (existingSubCategory != null)
      {
        return Json(new { success = false, message = Messages.Data_Already_Exists });
      }

      subCategory.Id = Guid.NewGuid();
      subCategory.Status = true;
      _DbContext.SubCategories.Add(subCategory);
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true, subCategory });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleMainCategoryStatus([FromBody] StatusUpdateModel model)
    {
      var mainCategory = await _DbContext.MainCategories.FindAsync(model.Id);
      if (mainCategory == null)
        return Json(new { success = false, message = "Ana kategori bulunamadı." });

      mainCategory.Status = model.Status;

      var categories = await _DbContext.Categories.Where(c => c.MainCategoryId == model.Id).ToListAsync();
      foreach (var category in categories)
      {
        category.Status = model.Status;
        var subCategories = await _DbContext.SubCategories.Where(sc => sc.CategoryId == category.Id).ToListAsync();
        foreach (var sub in subCategories)
        {
          sub.Status = model.Status;
        }
      }

      await _DbContext.SaveChangesAsync();
      return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleCategoryStatus([FromBody] StatusUpdateModel model)
    {
      var category = await _DbContext.Categories.FindAsync(model.Id);
      category.Status = model.Status;
      var subCategories = await _DbContext.SubCategories.Where(sc => sc.CategoryId == model.Id).ToListAsync();
      foreach (var subCategory in subCategories)
      {
        subCategory.Status = model.Status;
      }
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> ToggleSubCategoryStatus([FromBody] StatusUpdateModel model)
    {
      var subCategory = await _DbContext.SubCategories.FindAsync(model.Id);
      var parentCategory = await _DbContext.Categories.FindAsync(subCategory.CategoryId);
      if (parentCategory == null || parentCategory.Status == false)
      {
        return Json(new { success = false, message = "Ana kategori pasif olduğu için alt kategori durumu değiştirilemez." });
      }
      subCategory.Status = model.Status;
      await _DbContext.SaveChangesAsync();
      return Json(new { success = true });
    }
  }
}
