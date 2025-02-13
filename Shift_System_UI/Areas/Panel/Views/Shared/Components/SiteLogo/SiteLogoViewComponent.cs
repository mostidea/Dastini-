using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Areas.Panel.Views.Shared.Components.SiteLogo
{
    public class SiteLogoViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _DbContext;

        public SiteLogoViewComponent(ApplicationDbContext context)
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
