using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Extensions;
using Shift_System.Application.Interfaces;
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
        private readonly PapelPaymentService _paymentService;

        public HomeController(ApplicationDbContext dbContext, SlugGenerator slugGenerator, PapelPaymentService paymentService)
        {
            _DbContext = dbContext;
            _SlugGenerator = slugGenerator;
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View();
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
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddContact([FromBody] AddTicketMarketDto dto)
        {
            if (new[] { dto.NameSurname, dto.EMail, dto.Phone, dto.Message }.Any(string.IsNullOrWhiteSpace))
                return Json(false);
            var _data = new TicketMarket
            {
                Slug = await _SlugGenerator.GenerateUniqueSlugAsync<TicketMarket>(p => p.Slug),
                NameSurname = dto.NameSurname,
                EMail = dto.EMail,
                Phone = dto.Phone,
                Subject = dto.Subject,
                Message = dto.Message,
                UserId = User.Identity.IsAuthenticated ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null
            };
            await _DbContext.AddAsync(_data);
            await _DbContext.SaveChangesAsync();
            return Json(true);
        }







        [HttpGet]
        public IActionResult Odeme()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> StartPayment(string amount)
        {
            var result = await _paymentService.StartThreeDPayment(Convert.ToDecimal(amount) * 100); // Kuruş

            if (result.Code == 0)
            {
                var paymentUrl = $"https://pf-payment-external-uat.papel.com.tr/api/Payment/ThreeDSecure/{result.ThreeDSessionId}?amount={amount}&lang=tr";
                return Json(new { success = true, redirectUrl = paymentUrl });
            }

            return Json(new { success = false, message = result.Message });
        }


        [HttpGet]
        [HttpPost]
        public IActionResult Callback([FromQuery] string orderId, [FromForm] PapelCallbackModel model)
        {
            // DEBUG MODE: Gelen veriyi gör
            Console.WriteLine("Callback GELDİ");
            Console.WriteLine($"OrderId: {orderId}");
            Console.WriteLine($"Code: {model?.Code}");
            Console.WriteLine($"BankResponseCode: {model?.BankResponseCode}");
            Console.WriteLine($"BankResponseMessage: {model?.BankResponseMessage}");
            Console.WriteLine($"TransactionId: {model?.TransactionId}");

            if (model != null && model.Code == 0 && model.BankResponseCode == "00")
            {
                return RedirectToAction("PaymentResult", new { status = "success" });
            }

            return RedirectToAction("PaymentResult", new { status = "failed" });
        }



        [HttpGet]
        public IActionResult PaymentResult(string status)
        {
            ViewBag.Status = status;
            return View();
        }
    }

    public class PapelCallbackModel
    {
        public string OrderId { get; set; }
        public string BankResponseCode { get; set; }
        public string BankResponseMessage { get; set; }
        public string TransactionId { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }
}
