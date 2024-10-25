namespace Shift_System.Domain.Entities.Models
{
    public class PaymentNotificationModel
    {
        public string merchant_oid { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string total_amount { get; set; } = string.Empty;
        public string hash { get; set; } = string.Empty;
    }
}
