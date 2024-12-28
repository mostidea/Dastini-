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
        private readonly IMediator _Mediator;
        public ProductsController(IMediator mediator)
        {
            _Mediator = mediator;
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var getAllProductsQuery = new GetAllProductsQuery
            {
                UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier))
            };
            return Ok(await _Mediator.Send(getAllProductsQuery));
        }

        [HttpGet("GetProductsWithPage")]
        public async Task<IActionResult> GetProductsWithPage([FromQuery] GetAllProductsQueryWithPagination queryWithPagination)
        {
            return Ok(await _Mediator.Send(queryWithPagination));
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromQuery] CreateProductCommand command)
        {
            command.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(await _Mediator.Send(command));
        }

        [HttpGet("GetProductsById")]
        public async Task<IActionResult> GetProductsById([FromQuery] GetProductsByIdQuery query)
        {
            query.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(await _Mediator.Send(query));
        }

        [HttpPost("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromQuery] UpdateProductsCommand command)
        {
            return Ok(await _Mediator.Send(command));
        }

        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromQuery] DeleteProductCommand command)
        {
            command.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return Ok(await _Mediator.Send(command));
        }

        [HttpDelete("DeleteProductImage")]
        public async Task<IActionResult> DeleteProductImage([FromQuery] DeleteProductImageCommand command)
        {
            return Ok(await _Mediator.Send(command));
        }

        [HttpGet("SetShowCaseCommand")]
        public async Task<IActionResult> SetShowCaseCommand([FromQuery] SetShowCaseCommand command)
        {
            return Ok(await _Mediator.Send(command));
        }

    }
}
