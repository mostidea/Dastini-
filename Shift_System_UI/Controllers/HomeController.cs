using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Extensions;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
  [AllowAnonymous]
  public class HomeController : Controller
  {
    private readonly ApplicationDbContext _DbContext;
    private readonly SlugGenerator _SlugGenerator;

    public HomeController(ApplicationDbContext dbContext, SlugGenerator slugGenerator)
    {
      _DbContext = dbContext;
      _SlugGenerator = slugGenerator;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var userFavouriteIds = new List<Guid>();
      if (!string.IsNullOrEmpty(userId))
      {
        userFavouriteIds = await _DbContext.Favourites.Where(f => f.UserId == userId).Select(f => f.ProductVariantId).ToListAsync();
      }
      ViewBag.UserFavourites = userFavouriteIds;
      var purchasedProductIds = await _DbContext.OrderDetailMarkets.Select(od => od.ProductId).Distinct().ToListAsync();
      var purchasedSubCategoryIds = await _DbContext.Products.Where(p => purchasedProductIds.Contains(p.Id)).Select(p => p.SubCategoryId).Distinct().ToListAsync();

      var relatedProducts = await _DbContext.Products.Where(p => purchasedSubCategoryIds.Contains(p.SubCategoryId) && !purchasedProductIds.Contains(p.Id)).Include(p => p.ProductImages).Include(p => p.ProductVariants)
    .Include(p => p.ProductFeedbacks).ToListAsync();

      var otherProducts = await _DbContext.Products.Where(p => !purchasedProductIds.Contains(p.Id)).Include(p => p.ProductImages).Include(p => p.ProductVariants).Include(p => p.ProductFeedbacks).ToListAsync();

      var rng = new Random();
      var finalProducts = relatedProducts.OrderBy(x => rng.Next()).Take(6).ToList();
      finalProducts.AddRange(otherProducts.Where(p => !finalProducts.Any(fp => fp.Id == p.Id)).OrderBy(x => rng.Next()).Take(12 - finalProducts.Count));
      if (finalProducts.Count < 12)
      {
        var allProducts = await _DbContext.Products.Include(p => p.ProductImages).Include(p => p.ProductVariants).Include(p => p.ProductFeedbacks).ToListAsync();
        finalProducts.AddRange(allProducts.Where(p => !finalProducts.Any(fp => fp.Id == p.Id)).OrderBy(x => rng.Next()).Take(12 - finalProducts.Count));
      }
      finalProducts = finalProducts.OrderBy(x => rng.Next()).ToList();
      var campaignGroups = await _DbContext.Campaigns.Include(c => c.SubCategory).ThenInclude(sc => sc.Category).GroupBy(c => new { c.Name, c.ImageUrl, c.DiscountRate }).Select(g => new CampaignGroupedViewModel { Id = g.First().Id, Name = g.Key.Name, ImageUrl = g.Key.ImageUrl, DiscountRate = g.Key.DiscountRate, SubCategoryNames = g.Select(x => x.SubCategory.Name).Distinct().ToList() }).ToListAsync();
      var bestSellingData = await _DbContext.OrderDetailMarkets.GroupBy(od => od.ProductId).Select(g => new { ProductId = g.Key, TotalSold = g.Sum(x => x.Quantity) }).OrderByDescending(x => x.TotalSold).Take(10).ToListAsync();
      var bestSellingIds = bestSellingData.Select(x => x.ProductId).ToList();

      var bestSellingProducts = await _DbContext.Products.Where(p => bestSellingIds.Contains(p.Id)).Include(p => p.ProductImages).Include(p => p.ProductVariants).Include(p => p.ProductFeedbacks).ToListAsync();

      var bestSellingViewModels = bestSellingProducts.Select(p => new BestSellingProductViewModel { Product = p, TotalSold = bestSellingData.First(x => x.ProductId == p.Id).TotalSold }).ToList();
      var brands = await _DbContext.Brands.ToListAsync();
      var campaigns = await _DbContext.Campaigns.ToListAsync();
      ViewBag.Campaigns = campaigns;
      var viewModel = new CampaignAndBestSellerViewModel { Campaigns = campaignGroups, BestSellingProducts = bestSellingViewModels, Brands = brands, RandomProducts = finalProducts };
      return View(viewModel);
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
      var mainCategories = await _DbContext.MainCategories.Where(mc => mc.Status == true)
          .Include(mc => mc.Categories.Where(c => c.Status == true)).ThenInclude(c => c.SubCategories.Where(sc => sc.Status == true)).ToListAsync();
      var html = new StringBuilder();
      foreach (var main in mainCategories)
      {
        html.AppendLine(@"<li class='onhover-category-list'>");
        html.AppendLine($@" <a href='/Products/Index?mainCategoryId={main.Id}' class='category-name'> <img src='https://themes.pixelstrap.com/fastkart/assets/svg/1/vegetable.svg' alt=''>
                <h6>{main.Name}</h6> <i class='fa-solid fa-angle-right'></i> </a>");
        html.AppendLine(@"<div class='onhover-category-box'>");
        int listCounter = 1;
        foreach (var category in main.Categories)
        {
          html.AppendLine($@"<div class='list-{listCounter}'>");
          html.AppendLine(@"<div class='category-title-box'>");
          html.AppendLine($@"<h5> <a href='/Products/Index?mainCategoryId={main.Id}&categoryId={category.Id}'> {category.Name} </a> </h5> ");
          html.AppendLine(" </div>");
          if (category.SubCategories != null && category.SubCategories.Any())
          {
            html.AppendLine("<ul>");
            foreach (var sub in category.SubCategories)
            {
              html.AppendLine($@"<li> <a href='/Products/Index?mainCategoryId={main.Id}&categoryId={category.Id}&subCategoryId={sub.Id}'>
                                {sub.Name} </a> </li>");
            }
            html.AppendLine("</ul>");
          }
          else
          {
            html.AppendLine("<small>-</small>");
          }
          html.AppendLine("</div>");
          listCounter++;
        }
        html.AppendLine("</div>");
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
    public async Task<IActionResult> Contact()
    {
      ViewBag.Subjects = await _DbContext.TicketSubjects.ToListAsync();
      return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddContact([FromBody] AddTicketMarketDto dto)
    {
      if (string.IsNullOrWhiteSpace(dto.NameSurname) || string.IsNullOrWhiteSpace(dto.EMail) || string.IsNullOrWhiteSpace(dto.Phone) || string.IsNullOrWhiteSpace(dto.Message) || dto.SubjectId == Guid.Empty)
      {
        return Json(false);
      }
      var _data = new TicketMarket
      {
        Slug = await _SlugGenerator.GenerateUniqueSlugAsync<TicketMarket>(p => p.Slug),
        NameSurname = dto.NameSurname,
        EMail = dto.EMail,
        Phone = dto.Phone,
        SubjectId = dto.SubjectId,
        Message = dto.Message,
        UserId = User.Identity.IsAuthenticated ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null
      };
      await _DbContext.AddAsync(_data);
      await _DbContext.SaveChangesAsync();
      return Json(true);
    }

    [HttpGet]
    public async Task<IActionResult> Announcements()
    {
      var descriptions = await _DbContext.Announcements.OrderByDescending(x => x.CreatedDate).Select(x => x.Description).ToListAsync();
      return Json(descriptions);
    }


  }
}
