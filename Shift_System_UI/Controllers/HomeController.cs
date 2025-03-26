using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
  [AllowAnonymous]
  public class HomeController : Controller
  {
    private readonly ApplicationDbContext _DbContext;
    public HomeController(ApplicationDbContext dbContext)
    {
      _DbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var banners = await _DbContext.Banners.Include(x => x.Sliders).ToListAsync();
      var brands = await _DbContext.Brands.ToListAsync();
      var viewModel = new HomeViewModel
      {
        Banners = banners,
        Brands = brands
      };
      return View(viewModel);
    }

    public class HomeViewModel
    {
      public List<Banner> Banners { get; set; }
      public List<Brand> Brands { get; set; }
    }

    public IActionResult ChangeLanguage(string culture)
    {
      Response.Cookies.Append(
          CookieRequestCultureProvider.DefaultCookieName,
          CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
          new CookieOptions
          {
            Expires = DateTime.UtcNow.AddYears(1),
            Path = "/",
            HttpOnly = false, // Bunu test etmek için false yapabilirsin
            Secure = false // Eğer HTTPS kullanmıyorsan bunu false yap
          }
      );

      return Redirect(Request.Headers["Referer"].ToString());
    }


    [HttpGet]
    public async Task<IActionResult> GetCategoriesHtml()
    {
      var mainCategories = await _DbContext.MainCategories
          .Where(mc => mc.Status == true)
          .Include(mc => mc.Categories.Where(c => c.Status == true))
          .ThenInclude(c => c.SubCategories.Where(sc => sc.Status == true))
          .ToListAsync();

      var html = new StringBuilder();

      html.AppendLine("<div class='mega-menu-wrapper d-flex'>");

      // Sol taraftaki ana kategoriler
      html.AppendLine("<div class='main-category-list' style='width: 250px; background-color: #f8f8f8; padding: 10px;'>");
      foreach (var main in mainCategories)
      {
        //html.AppendLine($@"
        //    <div class='main-category-item' data-target='menu-{main.Id}' style='display: flex; align-items: center; gap: 10px; padding: 8px; cursor: pointer;'>
        //        <img src='/icons/{main.Icon}' width='24' height='24' alt='icon' />
        //        <span>{main.Name}</span>
        //    </div>");
      }
      html.AppendLine("</div>");

      // Sağ taraftaki detay menüler
      html.AppendLine("<div class='sub-category-details flex-grow-1' style='background-color: #f0f8ff; padding: 20px;'>");
      foreach (var main in mainCategories)
      {
        html.AppendLine($"<div class='detail-menu' id='menu-{main.Id}' style='display: none;'>");
        html.AppendLine("<div class='row'>");

        foreach (var cat in main.Categories)
        {
          html.AppendLine("<div class='col-md-3'>");
          html.AppendLine($"<h6><a href='/Products/Index?mainCategoryId={main.Id}&categoryId={cat.Id}' style='font-weight:bold; color:#333'>{cat.Name}</a></h6>");
          foreach (var sub in cat.SubCategories)
          {
            html.AppendLine($@"<div style='margin-left: 10px;'><a href='/Products/Index?mainCategoryId={main.Id}&categoryId={cat.Id}&subCategoryId={sub.Id}'>{sub.Name}</a></div>");
          }
          html.AppendLine("</div>");
        }

        html.AppendLine("</div>");
        html.AppendLine("</div>");
      }
      html.AppendLine("</div>"); // sub-category-details

      html.AppendLine("</div>"); // mega-menu-wrapper

      return Content(html.ToString(), "text/html");
    }



    [HttpGet]
    public IActionResult Privacy()
    {
      ViewBag.PrivacyText = _DbContext.WebSiteSettings.FirstAsync(x => x.Name == "MarketSözleşme").Result.Value;
      return View();
    }

    [HttpGet]
    public IActionResult About()
    {
      return View();
    }

  }
}
