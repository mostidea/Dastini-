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
            var user = await _UserManager.GetUserAsync(User);
            var userId = Guid.Parse(user.Id);
            var isSuperAdmin = await _UserManager.IsInRoleAsync(user, "SuperAdmin");
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            var resultData = await _mediator.Send(new GetAllProductsQuery
            {
                UserId = userId,
                IsSuperAdmin = isSuperAdmin
            });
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
            var user = await _UserManager.GetUserAsync(User);
            query.UserId = Guid.Parse(user.Id);
            query.IsSuperAdmin = await _UserManager.IsInRoleAsync(user, "SuperAdmin");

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
            // Kullanıcı oturum açmışsa userId'yi al, değilse null bırak
            if (User.Identity.IsAuthenticated)
            {
                var user = await _UserManager.GetUserAsync(User);
                if (user != null)
                {
                    query.UserId = Guid.Parse(user.Id);
                }
            }
            query.IsMarket = true;
            // Alt kategori listesini ViewBag ile geç
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            // Ürün detayını getir
            var _result = await _mediator.Send(query);
            return View(_result.Data?.FirstOrDefault());
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> List()
        {
            Guid userId = Guid.Empty;
            // Kullanıcı oturum açmışsa userId'yi al, yoksa null bırak
            if (User.Identity.IsAuthenticated)
            {
                var user = await _UserManager.GetUserAsync(User);
                if (user != null)
                {
                    userId = Guid.Parse(user.Id);
                }
            }
            // Alt kategori listesini ViewBag ile geç
            ViewBag.SubCategoryList = _unitOfWork.Repository<SubCategory>().Entities.ToList();
            // userId'yi null geçerek ya da oturum açmış kullanıcı olarak ürünü listele
            var resultData = await _mediator.Send(new GetAllProductsQuery { UserId = userId, IsMarket = true });
            return View(resultData.Data);
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////// BURASI MARTKET BÖLÜMÜ
    }
}
