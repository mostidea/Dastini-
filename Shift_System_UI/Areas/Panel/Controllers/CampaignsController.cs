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
      return View(campaigns);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Campaign model, IFormFile? ImageFile, List<Guid> SubCategoryIds)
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

      if (!SubCategoryIds.Any())
      {
        return Json(new { success = false, message = "En az bir alt kategori seçmelisiniz!" });
      }

      foreach (var subId in SubCategoryIds)
      {
        var campaign = new Campaign
        {
          Name = model.Name,
          DiscountRate = model.DiscountRate,
          ImageUrl = model.ImageUrl,
          SubCategoryId = subId
        };
        await _UnitOfWork.Repository<Campaign>().AddAsync(campaign);
      }

      await _UnitOfWork.Save(new CancellationToken());

      return Json(new { success = true, message = "Kampanya başarıyla eklendi." });
    }

    [HttpGet]
    public async Task<IActionResult> Products(Guid id)
    {
      var campaign = await _UnitOfWork.Repository<Campaign>().Entities.Include(c => c.SubCategory).FirstOrDefaultAsync(c => c.Id == id);
      if (campaign == null)
      {
        return NotFound();
      }
      var query = _UnitOfWork.Repository<Product>().Entities.Include(x => x.ProductImages).Include(x => x.SubCategory).ThenInclude(sc => sc.Category).ThenInclude(c => c.MainCategory).AsQueryable();
      if (campaign.SubCategoryId.HasValue)
      {
        query = query.Where(p => p.SubCategoryId == campaign.SubCategoryId);
      }
      else
      {
        return BadRequest("Kampanya için kategori tanımlanmamış.");
      }
      var products = await query.ToListAsync();
      ViewBag.Campaign = campaign;
      return View(products);
    }

  }
}
