using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;

namespace Shift_System.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]

    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("start-three-d")]
        public async Task<IActionResult> StartThreeD()
        {
            var threeDSessionId = await _paymentService.InitThreeDAsync();
            return Ok(new { ThreeDSessionId = threeDSessionId });
        }

        [HttpPost("process-card")]
        public async Task<IActionResult> ProcessCard([FromBody] string threeDSessionId)
        {
            var result = await _paymentService.ProcessCardFormAsync(threeDSessionId);
            return Content(result, "text/html");
        }
    }
}