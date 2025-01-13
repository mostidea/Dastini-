using Application.Features.Payment;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Commands;
using Shift_System.Application.Features.Shifts.Commands;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Diagnostics;

namespace Shift_System_UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly UserManager<AppUser> _UserManager;
        private readonly IUnitOfWork _UnitOfWork;

        public HomeController(IMediator mediator, UserManager<AppUser> userManager, IUnitOfWork unitOfWork)
        {
            _Mediator = mediator;
            _UserManager = userManager;
            _UnitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
     CookieRequestCultureProvider.DefaultCookieName,
     CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
     new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30) }
 );
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> AddShift([FromBody] CreateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetShift(Guid id)
        {
            var _shift = await _UnitOfWork.Repository<ShiftList>().GetByIdAsync(id);
            if (_shift != null)
            {
                return Json(_shift);
            }
            return BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateShift([FromBody] UpdateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }

        [HttpGet]
        public async Task<ActionResult> Deleteshift(Guid id)
        {
            var result = await _Mediator.Send(new DeleteShiftCommand(id));
            return Json(result);
        }

        [HttpPost]
        public async Task<ActionResult> DeleteForSelected([FromBody] List<Guid> ids)
        {
            var results = ids.Select(async id =>
            {
                var result = await _Mediator.Send(new DeleteShiftCommand(id));
                return new
                {
                    Id = id,
                    Success = result.Succeeded,
                    Message = result.Message,
                };
            }).ToList();
            var resolvedResults = await Task.WhenAll(results);
            return Json(new { success = true, results = resolvedResults });
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<GetAllShiftsDto>>> GetShiftsWithPagination([FromQuery] GetShiftsWithPaginationQuery query)
        {
            var result = new GetShiftsWithPaginationValidator().Validate(query);
            return result.IsValid
                ? Json(await _Mediator.Send(query))
                : BadRequest(result.Errors.Select(x => x.ErrorMessage).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> GetShiftsWithPaginationDynamic([FromBody] DynamicQuery query)
        {
            return Json(await _Mediator.Send(new GetShiftsDinamik(query)));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Payment([FromQuery] decimal total, [FromQuery] Guid addressId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { isAuthenticated = false, message = Messages.Login_For_Payment });
            }
            var command = new PaymentCommand
            {
                UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id),
                Price = (int)total
            };
            string _UserId = _UserManager.GetUserAsync(User).Result?.Id;
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            if (basket == null || !basket.Any())
            {
                return BadRequest("Sepet boş.");
            }
            var createOrderCommand = new CreateOrderCommand
            {
                Merchant_oid = "76ee731b-55b0",
                AddressId = addressId,
                UserId = _UserId,
                PaymentMethodId = Guid.Parse("fd7807e5-d6e3-4368-a314-d26898045012"),
                OrderDetails = basket.Select(item => new CreateOrderDetailDto
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };
            var result = await _Mediator.Send(createOrderCommand);
            if (!result.Succeeded)
            {
                return Json(result);
            }
            else
            {
                HttpContext.Session.Remove("Basket");
                return Json(result);
            }
            //var _paymentUrl = "https://www.sandbox.paypal.com/checkoutnow?token=TESTTOKEN12345";
            //return Json(new { isAuthenticated = true, paymentUrl = _paymentUrl });
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult PaymentSuccess()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult PaymentFailed()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(ErrorViewModel model)
        {
            return View(new ErrorViewModel { Message = model.Message, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //return View(new ErrorViewModel { Message = h,RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
