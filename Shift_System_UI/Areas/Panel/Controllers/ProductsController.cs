using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Products.Commands;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Repositories;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
  [Area("Panel")] // Bu satır çok önemli!
  public class ProductsController : Controller
  {
    private readonly IMediator _Mediator;
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IProductService _ProductService;

    public ProductsController(IMediator mediator, IUnitOfWork unitOfWork, IProductService productService)
    {
      _Mediator = mediator;
      _UnitOfWork = unitOfWork;
      _ProductService = productService;
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> Index()
    {

      var resultData = await _Mediator.Send(new GetAllProductsQuery());
      return View(resultData.Data);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> AddProduct([FromForm] CreateProductCommand command)
    {
      return Json(await _Mediator.Send(command));
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public IActionResult New()
    {
      ViewBag.BrandList = _UnitOfWork.Repository<Brand>().Entities.ToList();
      ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
      return View();
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> DetailsById(GetProductsByIdQuery query)
    {
      ViewBag.BrandList = _UnitOfWork.Repository<Brand>().Entities.ToList();
      ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
      var _result = await _Mediator.Send(query);
      return View(_result.Data.FirstOrDefault());
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> AddVariant([FromBody] Shift_System.Application.Features.Products.Queries.ProductVariantDto model)
    {
      return await _ProductService.AddVariant(model);
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteVariant(Guid id)
    {
      var variant = await _UnitOfWork.Repository<ProductVariant>().Entities.FirstOrDefaultAsync(x => x.Id == id);
      if (variant == null)
      {
        return NotFound(new { succeeded = false, message = Messages.Data_Not_Found_TR });
      }
      variant.Status = variant.Status != true;
      await _UnitOfWork.Repository<ProductVariant>().UpdateAsync(variant);
      await _UnitOfWork.Save(new CancellationToken());
      return Ok(new { succeeded = true, message = Messages.Updated_Success_TR });
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<JsonResult> UpdateVariant([FromBody] UpdateVariantDto model)
    {
      try
      {
        if (model == null || model.VariantId == Guid.Empty)
        {
          return Json(new { success = false, message = "Geçersiz istek!" });
        }
        var variant = await _UnitOfWork.Repository<ProductVariant>().Entities.FirstOrDefaultAsync(x => x.Id == model.VariantId);
        variant.Stock = model.Stock;
        variant.Price = model.Price;
        await _UnitOfWork.Repository<ProductVariant>().UpdateAsync(variant);
        await _UnitOfWork.Save(new CancellationToken());
        return Json(new { success = true, message = "Varyant başarıyla güncellendi!" });
      }
      catch (Exception ex)
      {
        return Json(new { success = false, message = "Hata oluştu: " + ex.Message });
      }
    }

    public class UpdateVariantDto
    {
      public Guid VariantId { get; set; }
      public int Stock { get; set; }
      public float Price { get; set; }
    }


    //[Authorize(Roles = "SuperAdmin")]
    //[HttpGet]
    //public async Task<IActionResult> DeleteProduct(DeleteProductCommand command)
    //{
    //    return Json(await _Mediator.Send(command));
    //}

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductsCommand command)
    {
      return Json(await _Mediator.Send(command));
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> DeleteProductImage([FromQuery] DeleteProductImageCommand command)
    {
      return Json(await _Mediator.Send(command));
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet]
    public async Task<IActionResult> SetShowCaseCommand([FromQuery] SetShowCaseCommand command)
    {
      return Ok(await _Mediator.Send(command));
    }




    [HttpPost]
    public async Task<IActionResult> ImportProducts([FromForm] ImportProductDto dto)
    {
      var result = await _ProductService.ImportProductsFromExcel(dto);
      if (!result.Succeeded)
        return BadRequest(result.Message);

      return Ok(result);
    }








    [Authorize(Roles = "Dealer")]
    [HttpGet]
    public async Task<IActionResult> List(string searchQuery = "", int page = 1, int pageSize = 100, string sortColumn = "Name", string sortOrder = "asc")
    {
      var query = _UnitOfWork.Repository<Product>().Entities.Include(p => p.ProductVariants)
      .Include(p => p.ProductImages).AsQueryable();

      if (!string.IsNullOrWhiteSpace(searchQuery))
      {
        query = query.Where(p => p.Name.Contains(searchQuery) || p.ProductVariants.Any(v => v.Code.Contains(searchQuery)));
      }

      var allowedColumns = new Dictionary<string, Expression<Func<Product, object>>>
        {
            { "Id", p => p.Id },
            { "Name", p => p.Name },
            { "Price", p => p.ProductVariants.FirstOrDefault().Price },
            { "Stock", p => p.ProductVariants.FirstOrDefault().Stock }
        };

      if (!allowedColumns.ContainsKey(sortColumn))
      {
        sortColumn = "Name";
      }

      query = sortOrder.ToLower() == "asc"
          ? query.OrderBy(allowedColumns[sortColumn])
          : query.OrderByDescending(allowedColumns[sortColumn]);

      // 📌 Sayfalama
      int totalItems = await query.CountAsync();
      var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      ViewBag.CurrentPage = page;
      ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
      ViewBag.TotalItems = totalItems;
      ViewBag.SearchQuery = searchQuery;
      ViewBag.PageSize = pageSize;
      ViewBag.SortColumn = sortColumn;
      ViewBag.SortOrder = sortOrder;

      return View(products);
    }

    [Authorize(Roles = "Dealer")]
    [HttpGet]
    public async Task<IActionResult> DetailsDealer(Guid productId)
    {
      var product = await _UnitOfWork.Repository<Product>().Entities
          .Include(p => p.ProductImages).Include(p => p.ProductVariants)
          .FirstOrDefaultAsync(p => p.Id == productId);

      var model = new ProductDetailsViewModel
      {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Images = product.ProductImages.Select(i => i.ImageUrl).ToList(),
        Variants = product.ProductVariants
              .Where(v => v.Status == true)
              .Select(v => new ProductVariantViewModel
              {
                Id = v.Id,
                Code = v.Code,
                Size = v.Size,
                Color = v.Color,
                Stock = v.Stock ?? 0,
                Price = (decimal)v.Price,
                QRCodeImage = v.QRCodeImage,
                BarcodeImage = v.BarcodeImage
              }).ToList()
      };

      return View(model);
    }

    public class ProductDetailsViewModel
    {
      public Guid Id { get; set; }
      public string Name { get; set; }
      public string Description { get; set; }
      public List<string> Images { get; set; } = new();
      public List<ProductVariantViewModel> Variants { get; set; } = new();
    }

    public class ProductVariantViewModel
    {
      public Guid Id { get; set; }
      public string Code { get; set; }
      public string Size { get; set; }
      public string Color { get; set; }
      public int Stock { get; set; }
      public decimal Price { get; set; }
      public string QRCodeImage { get; set; }
      public string BarcodeImage { get; set; }
    }
  }
}