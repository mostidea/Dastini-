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
        private readonly IMediator _Mediator;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        public ProductsController(IMediator mediator, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _Mediator = mediator;
            _UnitOfWork = unitOfWork;
            _UserManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _UserManager.GetUserAsync(User);
            var isSuperAdmin = await _UserManager.IsInRoleAsync(user, "SuperAdmin");
            ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
            var resultData = await _Mediator.Send(new GetAllProductsQuery
            {
                UserId = Guid.Parse(user.Id),
                IsSuperAdmin = isSuperAdmin
            });
            return View(resultData.Data);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> List()
        {
            var user = await _UserManager.GetUserAsync(User);
            var isSuperAdmin = await _UserManager.IsInRoleAsync(user, "SuperAdmin");
            var resultData = await _Mediator.Send(new GetAllProductsQuery
            {
                UserId = Guid.Parse(user.Id),
                IsSuperAdmin = isSuperAdmin
            });
            return View(resultData.Data);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromForm] CreateProductCommand command)
        {
            command.UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            return Json(await _Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> ProductsById(GetProductsByIdQuery query)
        {
            var user = await _UserManager.GetUserAsync(User);
            query.UserId = Guid.Parse(user.Id);
            query.IsSuperAdmin = await _UserManager.IsInRoleAsync(user, "SuperAdmin");

            ViewBag.SubCategoryList = _UnitOfWork.Repository<SubCategory>().Entities.ToList();
            var _result = await _Mediator.Send(query);
            return View(_result.Data?.FirstOrDefault());
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProduct(DeleteProductCommand command)
        {
            command.UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id); 
            return Json(await _Mediator.Send(command));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductsCommand command)
        { 
            return Json(await _Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteProductImage([FromQuery] DeleteProductImageCommand command)
        { 
            return Json(await _Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> SetShowCaseCommand([FromQuery] SetShowCaseCommand command)
        { 
            return Ok(await _Mediator.Send(command));
        }

    }
}
