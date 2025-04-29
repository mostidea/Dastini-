using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _paymentService;
        private readonly PapelCallbackValidator _callbackValidator;

        public PaymentController(PaymentService paymentService, PapelCallbackValidator callbackValidator)
        {
            _paymentService = paymentService;
            _callbackValidator = callbackValidator;
        }

        [HttpPost("start-3d-payment")]
        public async Task<IActionResult> StartThreeDPayment([FromQuery] long amount, [FromQuery] string orderId, [FromQuery] int installmentCount = 0)
        {
            var result = await _paymentService.StartThreeDPaymentAsync(amount, orderId, installmentCount);
            return result.Code == 0 ? Ok(result) : BadRequest(result);
        }

        [HttpPost("callback")]
        public IActionResult Callback([FromForm] PapelCallbackDto callback)
        {
            if (!_callbackValidator.ValidateHash(callback))
                return BadRequest(new { error = "Hash doğrulama başarısız." });

            if (callback.RequestStatus == 1)
            {
                Console.WriteLine($"Ödeme başarılı. OrderId: {callback.OrderId}, TransactionId: {callback.TransactionId}");
                return Ok(new { message = "Ödeme başarıyla alındı.", orderId = callback.OrderId });
            }
            else
            {
                Console.WriteLine($"Ödeme başarısız. OrderId: {callback.OrderId}, BankResponseMessage: {callback.BankResponseMessage}");

                return BadRequest(new { message = "Ödeme başarısız.", orderId = callback.OrderId });
            }
        }
    }
}