using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Products.Commands;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IUnitOfWork _UnitOfWork;
        public ProductsController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _Mediator = mediator;
            _UnitOfWork = unitOfWork;
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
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
        public async Task<IActionResult> ProductsById(GetProductsByIdQuery query)
        {
            ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
            var _result = await _Mediator.Send(query);
            return View(_result.Data?.FirstOrDefault());
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> DeleteProduct(DeleteProductCommand command)
        {
            return Json(await _Mediator.Send(command));
        }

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








        //burası bayilerin ürünleri görebileceği arayabileceği ve sepete ekleyebileceği kısmım.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var resultData = await _Mediator.Send(new GetAllProductsQuery());
            return View(resultData.Data);
        }

    }
}
