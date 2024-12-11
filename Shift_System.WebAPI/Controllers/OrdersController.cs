using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Commands;
using Shift_System.Application.Features.Orders.Queries;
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
            //command.PaymentMethodId = Guid.Parse("76EE731B-55B0-4876-9FAD-D3308477F26D");
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

        [HttpGet("GetOrders")]
        public async Task<IActionResult> GetOrders()
        {
            var _GetAllOrdersQuery = new GetAllOrdersQuery
            {
                UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            };
            var resultData = await _mediator.Send(_GetAllOrdersQuery);
            return Ok(resultData);
        }


    }
}
