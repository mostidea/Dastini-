namespace Shift_System.Domain.Entities.Models
{
	public class PaymentSettings
	{
		public long ClientId { get; set; }
		public string ApiUser { get; set; }
		public string ApiPass { get; set; }
		public string BaseUrl { get; set; }
		public string CallbackUrl { get; set; }
	}

	public class PaymentCallbackModel
	{
		public long ClientId { get; set; }
		public string OrderId { get; set; }
		public int MdStatus { get; set; }
		public string ThreeDSessionId { get; set; }
		public string BankResponseCode { get; set; }
		public string BankResponseMessage { get; set; }
		public int RequestStatus { get; set; }
		public string HashParams { get; set; }
		public string Hash { get; set; }
		public int Code { get; set; }
		public string Message { get; set; }
	}

}
