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
            var mainCategories = await _DbContext.MainCategories.Where(mc => mc.Status == true).Include(mc => mc.Categories.Where(c => c.Status == true)).ThenInclude(c => c.SubCategories.Where(sc => sc.Status == true)).ToListAsync();
            var html = new StringBuilder();
            foreach (var main in mainCategories)
            {
                html.AppendLine(@"<li class='onhover-category-list'>");
                // Main Category clickable
                html.AppendLine($@"
            <a href='/Products/Index?mainCategoryId={main.Id}' class='category-name'>
              				<img src='https://themes.pixelstrap.com/fastkart/assets/svg/1/vegetable.svg'>
                <h6>{main.Name}</h6>
                <i class='fa-solid fa-angle-right'></i>
            </a>");
                html.AppendLine(@"<div class='onhover-category-box'>");
                html.AppendLine(@"<div class='list-1'>");
                foreach (var category in main.Categories)
                {
                    html.AppendLine(@"<div class='category-title-box'>");
                    // Category clickable
                    html.AppendLine($@"<h5>
                <a href='/Products/Index?mainCategoryId={main.Id}&categoryId={category.Id}'>
                    {category.Name}
                </a>
            </h5>");
                    html.AppendLine("</div>");
                    html.AppendLine("<ul>");
                    foreach (var sub in category.SubCategories)
                    {
                        // SubCategory clickable
                        html.AppendLine($@"<li>
                    <a href='/Products/Index?mainCategoryId={main.Id}&categoryId={category.Id}&subCategoryId={sub.Id}'>
                        {sub.Name}
                    </a>
                </li>");
                    }
                    html.AppendLine("</ul>");
                }

                html.AppendLine("</div>"); // .list-1
                html.AppendLine("</div>"); // .onhover-category-box
                html.AppendLine("</li>");
            }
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

        [HttpGet]
        public IActionResult deneme()
        {
            return View();
        }

    }
}
