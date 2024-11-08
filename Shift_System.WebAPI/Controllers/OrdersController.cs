using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Commands;
using System.Security.Claims;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }



        [HttpPost("AddOrder")]
        public async Task<IActionResult> AddOrder([FromBody] CreateOrderCommand command)
        {
            command.UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }



    }
}
