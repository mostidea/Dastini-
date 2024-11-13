using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Products.Commands;
using Shift_System.Application.Features.Products.Queries;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        public ProductsController(IMediator mediator, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _UserManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse((await _UserManager.GetUserAsync(User)).Id);
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            var resultData = await _mediator.Send(new GetAllProductsQuery { UserId = userId });
            return View(resultData.Data);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromForm] CreateProductCommand command)
        {
            command.UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var _resultdata = await _mediator.Send(command);
            return Json(_resultdata);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductsById(GetProductsByIdQuery query)
        {
            query.UserId = Guid.Parse((await _UserManager.GetUserAsync(User)).Id);
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            var _result = await _mediator.Send(query);
            return View(_result.Data?.FirstOrDefault());
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProduct(DeleteProductCommand command)
        {
            command.UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var _resultdata = await _mediator.Send(command);
            return Json(_resultdata);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductsCommand command)
        {
            var _result = await _mediator.Send(command);
            return Json(_result);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProductImage([FromQuery] DeleteProductImageCommand command)
        {
            var _resultdata = await _mediator.Send(command);
            return Json(_resultdata);
        }

        [HttpGet]
        public async Task<IActionResult> SetShowCaseCommand([FromQuery] SetShowCaseCommand command)
        {
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }









        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////// BURASI MARTKET BÖLÜMÜ
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(GetProductsByIdQuery query)
        {
            query.UserId = Guid.Parse((await _UserManager.GetUserAsync(User)).Id);
            query.IsMarket = true;
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            var _result = await _mediator.Send(query);
            return View(_result.Data?.FirstOrDefault());
        }


        [HttpGet]
        public async Task<IActionResult> List()
        {
            var userId = Guid.Parse((await _UserManager.GetUserAsync(User)).Id);
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            var resultData = await _mediator.Send(new GetAllProductsQuery { UserId = userId, IsMarket = true });
            return View(resultData.Data);
        }
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////// BURASI MARTKET BÖLÜMÜ
    }
}
