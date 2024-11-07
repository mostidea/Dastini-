using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Products.Commands;
using Shift_System.Application.Features.Products.Queries;
using System.Security.Claims;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var getAllProductsQuery = new GetAllProductsQuery();
            var resultData = await _mediator.Send(getAllProductsQuery);
            return Ok(resultData);
        }


        [HttpGet("GetProductsWithPage")]
        public async Task<IActionResult> GetProductsWithPage()
        {
            var getAllProductsQuery = new GetAllProductsQueryWithPagination();
            var resultData = await _mediator.Send(getAllProductsQuery);
            return Ok(resultData);
        }



        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromQuery] CreateProductCommand command)
        {
            command.UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }



        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromQuery] DeleteProductCommand command)
        {
            command.UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

    }
}
