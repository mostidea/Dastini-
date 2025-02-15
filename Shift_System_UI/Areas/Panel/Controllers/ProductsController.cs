using System.Linq.Dynamic.Core;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Products.Commands;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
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





        public IActionResult All()
        {
            return View();
        }




        [HttpPost]
        public async Task<IActionResult> ImportProducts([FromForm] ImportProductDto dto)
        {
            var result = await _ProductService.ImportProductsFromExcel(dto);
            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok(result);
        }




        //burası bayilerin ürünleri görebileceği arayabileceği ve sepete ekleyebileceği kısmım.
        [Authorize(Roles = "Dealer")]
        [HttpGet]
        public IActionResult List()
        {
            return View();
        }

        [Authorize(Roles = "Dealer")]
        [HttpGet]
        public async Task<JsonResult> GetProducts(string searchQuery = "", int page = 1, int pageSize = 1, string sortColumn = "Name", string sortOrder = "asc")
        {
            using (var _cnn = DapperContext.CreateConnection())
            {
                object parameters = new
                {
                    SearchQuery = $"%{searchQuery}%",
                    Offset = (page - 1) * pageSize,
                    PageSize = pageSize
                };

                string[] allowedColumns = { "Name", "Price", "Stock" };
                if (!allowedColumns.Contains(sortColumn))
                {
                    sortColumn = "Name";
                }
                sortOrder = sortOrder.ToLower() == "asc" ? "ASC" : "DESC";

                string query = $@"
            WITH FilteredProducts AS (
                SELECT DISTINCT p.Id, p.Name, 
                    (SELECT TOP 1 ImageUrl FROM ProductImages pi WHERE pi.ProductId = p.Id AND pi.ShowCase = 1) AS ImageUrl
                FROM Products p
                LEFT JOIN ProductVariants pv ON pv.ProductId = p.Id
                WHERE p.Name LIKE @SearchQuery OR pv.Code LIKE @SearchQuery
            )
            SELECT * FROM FilteredProducts 
            ORDER BY {sortColumn} {sortOrder}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

            SELECT COUNT(*) FROM Products p
            LEFT JOIN ProductVariants pv ON pv.ProductId = p.Id
            WHERE p.Name LIKE @SearchQuery OR pv.Code LIKE @SearchQuery;
        ";

                var multi = await _cnn.QueryMultipleAsync(query, parameters);
                var products = (await multi.ReadAsync()).ToList();
                int totalCount = await multi.ReadFirstOrDefaultAsync<int>();

                return Json(new { success = true, data = products, totalCount });
            }
        }

        [Authorize(Roles = "Dealer")]
        [HttpGet]
        public async Task<JsonResult> GetProductDetails(Guid productId)
        {
            try
            {
                using (var _cnn = DapperContext.CreateConnection())
                {
                    string productQuery = @"
                SELECT p.Id, p.Name, p.Description
                FROM Products p
                WHERE p.Id = @ProductId";

                    var product = await _cnn.QueryFirstOrDefaultAsync(productQuery, new { ProductId = productId });
                    if (product == null)
                    {
                        return Json(new { success = false, message = "Ürün bulunamadı." });
                    }

                    // 📌 Tüm görselleri getir
                    string imagesQuery = @"
                SELECT ImageUrl FROM ProductImages 
                WHERE ProductId = @ProductId";
                    var images = await _cnn.QueryAsync<string>(imagesQuery, new { ProductId = productId });

                    // 📌 Ürün varyantlarını getir
                    string variantQuery = @"
                SELECT Id, Name, QRCodeImage, BarcodeImage, Code , Stock, Price, Size, Color 
                FROM ProductVariants 
                WHERE Status = 1 and ProductId = @ProductId";
                    var variants = await _cnn.QueryAsync(variantQuery, new { ProductId = productId });

                    return Json(new { success = true, product, images, variants });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

    }
}
