using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Models;
using System.Security.Cryptography;
using System.Text;

namespace Shift_System.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PaymentController : ControllerBase
	{
		private readonly IConfiguration _configuration;
		private readonly PaymentSettings _settings;

		public PaymentController(IConfiguration configuration)
		{
			_configuration = configuration;
			_settings = _configuration.GetSection("PapelPaymentSettings").Get<PaymentSettings>();
		}

		[HttpPost("Result")] // 👈 Route net: /api/payment/callback
		public IActionResult PaymentResult([FromForm] PaymentCallbackModel model)
		{
			// ✅ Hash doğrulaması
			string hashString = _settings.ApiPass + model.ClientId + _settings.ApiUser + model.OrderId + model.MdStatus + model.BankResponseCode +
								model.BankResponseMessage + model.RequestStatus;

			string generatedHash = GenerateHashFromCallback(hashString);
			if (model.Hash != generatedHash)
			{
				return BadRequest("Hash doğrulaması başarısız.");
			}
			// ✅ Ödeme başarılı mı?
			if (model.Code == 0 && model.RequestStatus == 1 && model.BankResponseCode == "00")
			{
				// 🚀 Sipariş durumunu değiştir
				// _unitOfWork.Repository<Order>().UpdateStatus(model.OrderId, OrderStatus.Paid);
			}
			return Ok(); // Papel bu yanıtı bekliyor
		}

		private string GenerateHashFromCallback(string inputData)
		{
			using var sha512 = SHA512.Create();
			var bytes = Encoding.UTF8.GetBytes(inputData);
			var hashBytes = sha512.ComputeHash(bytes);
			return Convert.ToBase64String(hashBytes);
		}
	}
}
