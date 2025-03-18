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
      var categories = await _DbContext.Categories.Where(x => x.Status == true).Include(c => c.SubCategories.Where(x => x.Status == true))
          .ToListAsync();
      string html = @"<div style='background-color:antiquewhite' class='sub-menu'><div class='menu-inner'>";
      foreach (var category in categories)
      {
        html += $@" <div class='col-menu'>  <h6 class='font-lg-bold mb-10'>
                 <a href='/Products/Index?categoryId={category.Id}' style='color: black; font-weight: bold;'>{category.Name}</a>
                </h6>  <hr /> ";
        foreach (var subCategory in category.SubCategories)
        {
          html += $"<a href='/Products/Index?categoryId={category.Id}&subCategoryId={subCategory.Id}'>{subCategory.Name}</a>";
        }
        html += "</div>";
      }
      //html += @"<div class='col-menu-2'><img src='/KidifyTheme/assets/imgs/template/megamenu.png'></div>";
      html += "</div></div>";
      return Content(html, "text/html");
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
