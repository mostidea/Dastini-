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
    public async Task<IActionResult> Announcements()
    {
      var _data = await _UnitOfWork.Repository<Announcement>().Entities.ToListAsync();
      return View(_data);
    }

    [HttpPost]
    public async Task<IActionResult> AddAnnouncement(string description)
    {
      var newItem = new Announcement { Description = description, };
      await _UnitOfWork.Repository<Announcement>().AddAsync(newItem);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAnnouncement(Guid id, string description)
    {
      var entity = await _UnitOfWork.Repository<Announcement>().GetByIdAsync(id);
      if (entity == null) return Json(new { success = false });
      entity.Description = description;
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAnnouncement(Guid id)
    {
      var entity = await _UnitOfWork.Repository<Announcement>().GetByIdAsync(id);
      if (entity == null) return Json(new { success = false });
      await _UnitOfWork.Repository<Announcement>().DeleteAsync(entity);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true });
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
        var originalFileName = Path.GetFileName(ImageFile.FileName);
        var cleanedFileName = CleanFileName(originalFileName);
        var fileName = $"{Guid.NewGuid()}_{cleanedFileName}";
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/", fileName);
        await using (var stream = new FileStream(uploadPath, FileMode.Create))
          await ImageFile.CopyToAsync(stream);
        model.ImageUrl = "/uploads/" + fileName;
      }
      if (string.IsNullOrWhiteSpace(model.Name))
        return Json(new { success = false, message = "Başlık zorunludur!" });
      if (!SubCategoryIds.Any() && !BrandIds.Any())
        return Json(new { success = false, message = "En az bir alt kategori veya marka seçmelisiniz!" });
      static async Task<string> GenerateUniqueSlug(string baseSlug, IUnitOfWork uow)
      {
        var slug = baseSlug;
        var rnd = new Random();
        while (await uow.Repository<Campaign>().Entities.AnyAsync(c => c.Slug == slug))
        {
          slug = $"{baseSlug}-{rnd.Next(10000, 99999)}";
        }
        return slug;
      }
      if (SubCategoryIds.Any() && BrandIds.Any())
      {
        foreach (var subId in SubCategoryIds)
        {
          foreach (var brandId in BrandIds)
          {
            var slug = await GenerateUniqueSlug(model.Slug, _UnitOfWork);
            var camp = new Campaign
            {
              Slug = slug,
              Name = model.Name,
              DiscountRate = model.DiscountRate,
              ImageUrl = model.ImageUrl,
              SubCategoryId = subId,
              BrandId = brandId
            };
            await _UnitOfWork.Repository<Campaign>().AddAsync(camp);
          }
        }
      }
      else if (SubCategoryIds.Any())
      {
        foreach (var subId in SubCategoryIds)
        {
          var slug = await GenerateUniqueSlug(model.Slug, _UnitOfWork);
          var camp = new Campaign
          {
            Slug = slug,
            Name = model.Name,
            DiscountRate = model.DiscountRate,
            ImageUrl = model.ImageUrl,
            SubCategoryId = subId,
            BrandId = null
          };
          await _UnitOfWork.Repository<Campaign>().AddAsync(camp);
        }
      }
      else if (BrandIds.Any())
      {
        foreach (var brandId in BrandIds)
        {
          var slug = await GenerateUniqueSlug(model.Slug, _UnitOfWork);
          var camp = new Campaign
          {
            Slug = slug,
            Name = model.Name,
            DiscountRate = model.DiscountRate,
            ImageUrl = model.ImageUrl,
            SubCategoryId = null,
            BrandId = brandId
          };
          await _UnitOfWork.Repository<Campaign>().AddAsync(camp);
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

    private string CleanFileName(string fileName)
    {
      var invalidChars = Path.GetInvalidFileNameChars();
      string cleaned = string.Concat(fileName.Where(ch => !invalidChars.Contains(ch)));
      cleaned = cleaned.ToLowerInvariant().Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i").Replace("ö", "o").Replace("ş", "s").Replace("ü", "u").Replace(" ", "-");
      return cleaned;
    }

  }
}
