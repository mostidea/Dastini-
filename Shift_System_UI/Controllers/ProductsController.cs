using MediatR;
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
            var _subCategorylist = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            ViewBag.SubCategoryList = _subCategorylist;
            var _getAllProductsQuery = new GetAllProductsQuery();
            var _resultData = await _mediator.Send(_getAllProductsQuery);
            return View(_resultData.Data); // Sadece `Data` kısmını `View`'ye gönderiyoruz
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
            var userid = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var productControl = _unitOfWork.Repository<Product>().Entities.Where(x => x.CreatedBy == userid).ToList().Count();
            if (productControl != 0)
            {
                var _subCategorylist = _unitOfWork.Repository<SubCategory>().Entities.ToList();
                ViewBag.SubCategoryList = _subCategorylist;
                var _result = await _mediator.Send(query);
                return View(_result.Data.FirstOrDefault());
            }
            return Redirect("/Auth/AccessDenied/");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProduct(DeleteProductCommand command)
        {
            //var command = new DeleteProductCommand { Id = id };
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
    }
}
