using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Views.Shared.Components.HeaderTitle
{
    public class HeaderTitleMarketViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _DbContext;

        public HeaderTitleMarketViewComponent(ApplicationDbContext context)
        {
            _DbContext = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var preference = await _DbContext.WebSiteSettings.FirstOrDefaultAsync(p => p.Name == "Başlık");
            var title = preference?.Value ?? "Proje Başlık";
            return View("Default", title);
        }
    }
}
