using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using System.Security.Cryptography;
using System.Text;

namespace Shift_System.Application.Interfaces
{

	public interface IPaymentService
	{
		Task<string> Create3DPaymentSessionAsync(decimal amount, int currency, int installmentCount);
	}

	public class PaymentService : IPaymentService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly PaymentSettings _settings;
		private readonly HttpClient _httpClient;

		public PaymentService(IUnitOfWork unitOfWork, IConfiguration configuration)
		{
			_unitOfWork = unitOfWork;
			_settings = configuration.GetSection("PapelPaymentSettings").Get<PaymentSettings>();
			_httpClient = new HttpClient { BaseAddress = new Uri(_settings.BaseUrl) };
		}
		public async Task<string> Create3DPaymentSessionAsync(decimal amount, int currency, int installmentCount)
		{
			var rnd = new Random().Next(1000000, 9999999).ToString();
			var timeSpan = DateTime.Now.ToString("yyyyMMddHHmmss");
			var hash = GenerateHash(_settings.ApiPass, _settings.ClientId, _settings.ApiUser, rnd, timeSpan);

			var request = new
			{
				clientId = _settings.ClientId,
				apiUser = _settings.ApiUser,
				rnd = rnd,
				timeSpan = timeSpan,
				hash = hash,
				callbackUrl = _settings.CallbackUrl,
				amount = (long)(amount * 100),
				currency = currency,
				installmentCount = installmentCount
			};

			var content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

			try
			{
				var response = await _httpClient.PostAsync("/api/Payment/ThreeDPayment", content);
				string responseContent = await response.Content.ReadAsStringAsync();

				if (!response.IsSuccessStatusCode)
				{
					throw new Exception($"HTTP ERROR: {response.StatusCode} - {responseContent}");
				}

				return responseContent;
			}
			catch (Exception ex)
			{
				// Bu log sayesinde hatayı görürsün
				throw new Exception($"Papel ödeme başlatılırken hata oluştu: {ex.Message}");
			}
		}


		private string GenerateHash(string apiPass, long clientId, string apiUser, string rnd, string timeSpan)
		{
			var hashString = $"{apiPass}{clientId}{apiUser}{rnd}{timeSpan}";
			using var sha512 = new SHA512CryptoServiceProvider();
			var bytes = Encoding.UTF8.GetBytes(hashString);
			var hashBytes = sha512.ComputeHash(bytes);
			return Convert.ToBase64String(hashBytes);
		}
	}
}

