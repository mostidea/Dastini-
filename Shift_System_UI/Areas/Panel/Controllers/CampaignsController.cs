using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin")]
  public class CampaignsController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;

    public CampaignsController(IUnitOfWork unitOfWork)
    {
      _UnitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var campaigns = await _UnitOfWork.Repository<Campaign>().Entities.Include(c => c.SubCategory).ToListAsync();
      ViewBag.MainCategories = await _UnitOfWork.Repository<MainCategory>().Entities.ToListAsync();
      ViewBag.Categories = await _UnitOfWork.Repository<Category>().Entities.ToListAsync();
      ViewBag.SubCategories = await _UnitOfWork.Repository<SubCategory>().Entities.ToListAsync();
      ViewBag.Brands = await _UnitOfWork.Repository<Brand>().Entities.ToListAsync();
      return View(campaigns);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Campaign model, IFormFile? ImageFile, List<Guid> SubCategoryIds, List<Guid> BrandIds)
    {
      if (ImageFile != null)
      {
        var fileName = $"{Guid.NewGuid()}_{ImageFile.FileName}";
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/", fileName);
        using (var stream = new FileStream(path, FileMode.Create))
        {
          await ImageFile.CopyToAsync(stream);
        }
        model.ImageUrl = "/uploads/" + fileName;
      }

      if (string.IsNullOrWhiteSpace(model.Name))
      {
        return Json(new { success = false, message = "Başlık zorunludur!" });
      }

      if (!SubCategoryIds.Any() && (BrandIds == null || !BrandIds.Any()))
      {
        return Json(new { success = false, message = "En az bir alt kategori veya marka seçmelisiniz!" });
      }

      foreach (var subId in SubCategoryIds)
      {
        foreach (var brandId in BrandIds)
        {
          string slug;
          bool exists;
          do
          {
            var random = new Random();
            var randomCode = random.Next(10000, 99999);
            slug = $"{model.Slug}-{randomCode}";
            exists = await _UnitOfWork.Repository<Campaign>().Entities.AnyAsync(c => c.Slug == slug);
          } while (exists);

          var campaign = new Campaign
          {
            Slug = slug,
            Name = model.Name,
            DiscountRate = model.DiscountRate,
            ImageUrl = model.ImageUrl,
            SubCategoryId = subId,
            BrandId = brandId
          };

          await _UnitOfWork.Repository<Campaign>().AddAsync(campaign);
        }
      }

      await _UnitOfWork.Save(new CancellationToken());

      return Json(new { success = true, message = "Kampanya başarıyla eklendi." });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
      var repo = _UnitOfWork.Repository<Campaign>();
      var entity = await repo.GetByIdAsync(id);
      if (!string.IsNullOrEmpty(entity.ImageUrl))
      {
        var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", entity.ImageUrl.TrimStart('/'));
        if (System.IO.File.Exists(imagePath))
        {
          System.IO.File.Delete(imagePath);
        }
      }
      await repo.DeleteAsync(entity);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = "Kampanya ve görseli başarıyla silindi." });
    }

    [HttpPost]
    public async Task<IActionResult> Update(Guid Id, string Name, int DiscountRate)
    {
      var repo = _UnitOfWork.Repository<Campaign>();
      var entity = await repo.GetByIdAsync(Id);
      entity.Name = Name;
      entity.DiscountRate = DiscountRate;
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = "Kampanya başarıyla güncellendi." });
    }

  }
}
