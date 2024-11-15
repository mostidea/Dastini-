using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Orders.Commands;
using Shift_System.Domain.Entities.Models;
using Shift_System.Shared.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentResultController : ApiControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IMediator _mediator;

        public PaymentResultController(IConfiguration configuration, IMediator mediator)
        {
            _configuration = configuration;
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveNotification([FromForm] PaymentNotificationModel model)
        {
            string merchant_key = _configuration["PayTR:MerchantKey"];
            string merchant_salt = _configuration["PayTR:MerchantSalt"];
            string hash = model.hash;
            string hash_string = model.merchant_oid + model.status + model.total_amount + merchant_salt + model.hash;

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(merchant_key)))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(hash_string));
                var computedHashString = Convert.ToBase64String(computedHash);
                if (computedHashString != hash)
                {
                    return BadRequest("Invalid hash");
                }
            }

            if (model.status == "success")
            {
                string _UserId = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                var basket = HttpContext.Session.GetObjectFromJson<List<BasketItem>>("Basket");

                if (basket == null || !basket.Any())
                {
                    return BadRequest("Sepet boş.");
                }

                // Sipariş komutu hazırlanır
                var createOrderCommand = new CreateOrderCommand
                {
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
                    return BadRequest(result);
                }

                HttpContext.Session.Remove("Basket");

                return Ok(result);
            }

            return Ok("OK");
        }
    }
}
