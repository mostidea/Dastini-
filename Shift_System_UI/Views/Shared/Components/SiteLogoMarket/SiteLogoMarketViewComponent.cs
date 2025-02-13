using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Views.Shared.Components.SiteLogoMarket
{
    public class SiteLogoMarketViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _DbContext;

        public SiteLogoMarketViewComponent(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var preference = await _DbContext.WebSiteSettings.FirstOrDefaultAsync(p => p.Name == "Logo");
            var logourl = preference?.Value ?? "white";
            return View("Default", logourl);
        }
    }
}
