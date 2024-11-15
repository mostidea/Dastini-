using Application.Features.Payment;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Commands;
using Shift_System.Application.Features.Shifts.Commands;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Diagnostics;

namespace Shift_System_UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _UserManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public HomeController(IMediator mediator, UserManager<AppUser> userManager, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _UserManager = userManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Profile()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> AddShift([FromBody] CreateShiftCommand command)
        {
            var result = await _mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetShift(Guid id)
        {
            var _shift = await _unitOfWork.Repository<ShiftList>().GetByIdAsync(id);
            if (_shift != null)
            {
                return Json(_shift);
            }
            return BadRequest();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateShift([FromBody] UpdateShiftCommand command)
        {
            var result = await _mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<ActionResult> Deleteshift(Guid id)
        {
            var result = await _mediator.Send(new DeleteShiftCommand(id));
            return Json(result);
        }
        [HttpPost]
        public async Task<ActionResult> DeleteForSelected([FromBody] List<Guid> ids)
        {
            var results = new List<object>();
            foreach (var id in ids)
            {
                var result = await _mediator.Send(new DeleteShiftCommand(id));

                // Eğer result bir metodsa, sonucu almak için metodu çağırmalısınız.
                results.Add(new
                {
                    Id = id,
                    Success = result.Succeeded, // Örnek metod çağrısı, doğru metodu ekleyin.
                    Message = result.Message // Örnek metod çağrısı, doğru metodu ekleyin.
                });
            }

            return Json(new { success = true, results });
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<GetAllShiftsDto>>> GetShiftsWithPagination([FromQuery] GetShiftsWithPaginationQuery query)
        {
            var result = new GetShiftsWithPaginationValidator().Validate(query);
            return result.IsValid
                ? Json(await _mediator.Send(query))
                : BadRequest(result.Errors.Select(x => x.ErrorMessage).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> GetShiftsWithPaginationDynamic([FromBody] DynamicQuery query) =>
        Json(await _mediator.Send(new GetShiftsDinamik(query)));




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


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Payment(decimal total)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { isAuthenticated = false, message = Messages.Login_For_Payment });
            }
            var command = new PaymentCommand
            {
                UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id),
                Price = (int)total // Toplam tutarı PaymentCommand içine Price olarak gönderiyoruz
            };
            //var result = await _mediator.Send(command);


            //DENEME KAYIT
            string _UserId = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");
            if (basket == null || !basket.Any())
            {
                return BadRequest("Sepet boş.");
            }
            // Sipariş komutu hazırlanır
            var createOrderCommand = new CreateOrderCommand
            {
                Merchant_oid= "76ee731b-55b0",
                AddressId = Guid.Parse("76ee731b-55b0-4876-9fad-d3308477f26d"),
                UserId = _UserId,
                PaymentMethodId = Guid.Parse("76EE731B-55B0-4876-9FAD-D3308477F26D"), // Örnek ödeme yöntemi
                OrderDetails = basket.Select(item => new CreateOrderDetailDto
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };
            var result = await _mediator.Send(createOrderCommand);
            if (!result.Succeeded)
            {
                return Json(result);
            }
            else
            {
                HttpContext.Session.Remove("Basket");
                return Json(result);
            }
            //DENEME KAYIT

            //var _paymentUrl = "https://www.sandbox.paypal.com/checkoutnow?token=TESTTOKEN12345";
            //return Json(new { isAuthenticated = true, paymentUrl = _paymentUrl });
        }




        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(ErrorViewModel model)
        {
            return View(new ErrorViewModel { Message = model.Message, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //return View(new ErrorViewModel { Message = h,RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
