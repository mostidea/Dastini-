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
            model.Amount = 1;
            var sessionId = await _paymentService.InitThreeDSessionAsync(model);
            var html = await _paymentService.GetProcessCardHtmlAsync(model, sessionId);
            return Content(html, "text/html");
        }

        [HttpPost("payment-status/{threeDSessionId}")]
        public async Task<IActionResult> PaymentResult(string threeDSessionId)
        {
            var result = await _paymentService.CheckThreeDSessionResultAsync(threeDSessionId);

            //sipariş kaydedilir veya onaylanır

            var viewModel = new PaymentResultViewModel
            {
                IsSuccess = result.Code == 0,
                Message = result.Code == 0 ? "Ödeme Başarılı" : "Ödeme Başarısız",
                OrderId = result.OrderId,
                TransactionId = result.TransactionId,
                BankResponseMessage = result.BankResponseMessage
            };

            return View(viewModel);
        }

    }
}
