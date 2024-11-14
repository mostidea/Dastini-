using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Queries;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    public class OrdersController : Controller
    {

        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        public OrdersController(IMediator mediator, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _UserManager = userManager;
        }



        [HttpGet]
        public async Task<IActionResult> List()
        {
            var _GetAllOrdersQuery = new GetAllOrdersQuery();
            _GetAllOrdersQuery.UserId = _UserManager.GetUserAsync(User).Result.Id;
            var resultData = await _mediator.Send(_GetAllOrdersQuery);
            return View(resultData.Data);
        }




    }
}
