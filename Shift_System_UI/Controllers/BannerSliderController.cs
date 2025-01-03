using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class BannerSliderController : Controller
    {
        private readonly IBannerService _BannerService;
        public BannerSliderController(IBannerService bannerService)
        {
            _BannerService = bannerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _data = await _BannerService.GetBannerListAsync();
            if (_data.Succeeded)
                return View(_data.Data);
            else
                return View();
        }

    }
}
