using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Queries;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly UserManager<AppUser> _UserManager;
        public OrdersController(IMediator mediator, UserManager<AppUser> userManager)
        {
            _Mediator = mediator;
            _UserManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var _GetAllOrdersQuery = new GetAllOrdersQuery
            {
                UserId = _UserManager?.GetUserAsync(User)?.Result?.Id
            };
            var resultData = await _Mediator.Send(_GetAllOrdersQuery);
            return View(resultData.Data);
        }

    }
}
