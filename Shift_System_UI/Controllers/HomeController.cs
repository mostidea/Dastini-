using Application.Features.Payment;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Shifts.Commands;
using Shift_System.Application.Features.Shifts.Queries;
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

        public HomeController(IMediator mediator, UserManager<AppUser> userManager)
        {
            _mediator = mediator;
            _UserManager = userManager;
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

        [HttpPost("GetShiftsWithPaginationDynamic")]
        public async Task<IActionResult> GetShiftsWithPaginationDynamic([FromBody] DynamicQuery query) =>
 Json(await _mediator.Send(new GetShiftsDinamik(query)));






        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(ErrorViewModel model)
        {
            return View(new ErrorViewModel { Message = model.Message, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //return View(new ErrorViewModel { Message = h,RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Profile()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Payment(PaymentCommand command)
        {
            command.UserId = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var getframe = await _mediator.Send(command);
            ViewBag.PaymentUrl = getframe.IframeSrc;
            return View();
        }

    }
}
