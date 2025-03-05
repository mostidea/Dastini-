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


    }
}
