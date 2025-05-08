using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;

namespace Shift_System_UI.Controllers
{
  [AllowAnonymous]
  public class PaymentController : Controller
  {
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
      _paymentService = paymentService;
    }



    [HttpPost]
    public async Task<IActionResult> Pay(PaymentFormModel model)
    {
      var sessionId = await _paymentService.InitThreeDSessionAsync(model);
      var html = await _paymentService.GetProcessCardHtmlAsync(model, sessionId);
      return Content(html, "text/html");
    }


    [HttpGet("payment-status/{threeDSessionId}")]
    public async Task<IActionResult> PaymentResult(string threeDSessionId)
    {
      var result = await _paymentService.CheckThreeDSessionResultAsync(threeDSessionId);

      if (result.Code == 0)
      {
        // Ödeme Başarılı
        return Content($"Ödeme Başarılı. OrderId: {result.OrderId}, TransactionId: {result.TransactionId}");
      }
      else
      {
        // Ödeme Başarısız
        return Content($"Ödeme Başarısız. Mesaj: {result.Message}, Banka Mesajı: {result.BankResponseMessage}");
      }
    }


  }
}
