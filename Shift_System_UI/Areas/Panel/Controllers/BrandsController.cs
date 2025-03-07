using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")]
  [Authorize(Roles = "SuperAdmin,BrandAdmin")]
  public class BrandsController : Controller
  {

    private readonly IBrandService _BrandService;
    public BrandsController(IBrandService brandService)
    {
      _BrandService = brandService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] BrandFilterDto filter)
    {
      var result = await _BrandService.GetBrandsAsync(filter);

      ViewBag.CurrentPage = result.CurrentPage;
      ViewBag.TotalPages = result.TotalPages;
      ViewBag.TotalItems = result.TotalItems;
      ViewBag.SearchQuery = filter.SearchQuery;
      ViewBag.PageSize = filter.PageSize;
      ViewBag.SortColumn = filter.SortColumn;
      ViewBag.SortOrder = filter.SortOrder;

      return View(result.Brands);
    }

    [HttpPost]
    public async Task<IActionResult> AddBrand(IFormFile LogoFile, string Name)
    {
      var isSuccess = await _BrandService.AddBrandAsync(LogoFile, Name);
      return Ok(new { success = true, message = Messages.Added_Success_TR });
    }

  }
}
