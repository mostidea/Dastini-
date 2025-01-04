using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Interfaces;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Controllers
{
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
            if (_data.Succeeded)
                return View(_data.Data);
            else
                return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetBannerById(Guid id)
        {
            var _data = await _BannerService.GetBannerById(id);
            if (_data.Succeeded)
                return View(_data.Data);
            else
                return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetSlidersByBannerId(Guid id)
        {
            var _bannerdata = await _BannerService.GetBannerById(id);
            var resultdata = await _DbContext.Sliders.FirstOrDefaultAsync(x => x.Id == id);

            ViewBag.BannerId = id;
            var _sliderdata = await _SliderService.GetSlidersByBannerId(id);
            if (_sliderdata.Succeeded)
                return View(_sliderdata.Data);
            else
                return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddSlider([FromForm] CreateSliderDto dto)
        {
            //if (dto.ImageFile == null || dto.ImageFile.Length == 0)
            //{  //    return Json(new { success = false, message = "Görsel dosya zorunludur." }); //}
            var result = await _SliderService.AddSlider(dto);
            if (result.Succeeded)
            {
                return Json(result);
            }
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteSlider(Guid id)
        {
            var _result = await _SliderService.DeleteSlider(id);
            return Json(_result);
        }
    }
}
