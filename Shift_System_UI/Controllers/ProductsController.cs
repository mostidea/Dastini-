using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Products.Queries;

namespace Shift_System_UI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IMediator _mediator;
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var getAllProductsQuery = new GetAllProductsQuery();
            var resultData = await _mediator.Send(getAllProductsQuery);
            return View(resultData.Data); // Sadece `Data` kısmını `View`'ye gönderiyoruz
        }





    }
}
