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
    private readonly IPapelPaymentService _paymentService;

    public PaymentController(IPapelPaymentService paymentService)
    {
      _paymentService = paymentService;
    }

    [HttpGet("start")]
    public async Task<IActionResult> Start3DPayment()
    {
      var sessionId = await _paymentService.StartThreeDPaymentAsync();
      return Ok(new { threeDSessionId = sessionId });
    }

    [HttpPost("html")]
    public async Task<IActionResult> Get3DFormHtml([FromBody] string sessionId)
    {
      var html = await _paymentService.ProcessCardFormAsync(sessionId);
      return Content(html, "text/html");
    }

  }
}