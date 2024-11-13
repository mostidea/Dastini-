using MediatR;
using Microsoft.AspNetCore.Authorization;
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
            var _UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var getAllProductsQuery = new GetAllProductsQuery();
            getAllProductsQuery.UserId = _UserId;
            var resultData = await _mediator.Send(getAllProductsQuery);
            return Ok(resultData);
        }

        [HttpGet("GetProductsWithPage")]
        public async Task<IActionResult> GetProductsWithPage([FromQuery] GetAllProductsQueryWithPagination queryWithPagination)
        {
            var resultData = await _mediator.Send(queryWithPagination);
            return Ok(resultData);
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromQuery] CreateProductCommand command)
        {
            command.UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

        [HttpGet("GetProductsById")]
        public async Task<IActionResult> GetProductsById([FromQuery] GetProductsByIdQuery query)
        {
            query.UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var _result = await _mediator.Send(query);
            return Ok(_result);
        }

        [HttpPost("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromQuery] UpdateProductsCommand command)
        {
            var _result = await _mediator.Send(command);
            return Ok(_result);
        }

        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct([FromQuery] DeleteProductCommand command)
        {
            command.UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

        [HttpDelete("DeleteProductImage")]
        public async Task<IActionResult> DeleteProductImage([FromQuery] DeleteProductImageCommand command)
        {
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

        [HttpGet("SetShowCaseCommand")]
        public async Task<IActionResult> SetShowCaseCommand([FromQuery] SetShowCaseCommand command)
        {
            var _resultdata = await _mediator.Send(command);
            return Ok(_resultdata);
        }

    }
}
