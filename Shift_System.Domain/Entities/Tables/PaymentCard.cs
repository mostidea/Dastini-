using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class PaymentCard : BaseAuditableEntity
    {
        public string? CardNumber { get; set; } // Şifreli kart numarası
        public string? ExpiryDate { get; set; } // Şifreli son kullanma tarihi
        public string? CVV { get; set; } // Şifreli CVV
        public string? HolderName { get; set; }
    }
}
