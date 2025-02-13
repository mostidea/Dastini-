using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    [Authorize(Roles = "SuperAdmin")]
    public class BannerSliderController : Controller
    {
        private readonly IBannerService _BannerService;
        private readonly ISliderService _SliderService;
        private readonly ApplicationDbContext _DbContext;
        public BannerSliderController(IBannerService bannerService, ISliderService sliderService, ApplicationDbContext dbContext)
        {
            _BannerService = bannerService;
            _SliderService = sliderService;
            _DbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _data = await _BannerService.GetBannerListAsync();
            return View(_data.Data);
        }

        [HttpGet]
        public async Task<IActionResult> SlidersByBannerId(Guid id)
        {
            var _findBanner = await _DbContext.Banners.FirstOrDefaultAsync(x => x.Id == id);
            ViewBag.FindBanner = _findBanner;
            var resultdata = await _DbContext.Sliders.FirstOrDefaultAsync(x => x.Id == id);
            ViewBag.BannerId = id;
            var _sliderdata = await _SliderService.GetSlidersByBannerId(id);
            return View(_sliderdata.Data);
        }

        [HttpPost]
        public async Task<IActionResult> AddSlider([FromForm] CreateSliderDto dto)
        {
            var result = await _SliderService.AddSlider(dto);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSlider(Guid id)
        {
            var _result = await _SliderService.DeleteSlider(id);
            return Json(_result);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteBanner(Guid id)
        {
            var _result = await _SliderService.DeleteBanner(id);
            return Json(_result);
        }

    }
}
