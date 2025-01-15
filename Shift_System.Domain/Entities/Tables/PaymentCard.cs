using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class PaymentCard : BaseAuditableEntity
    {
        public string EncryptedCardNumber { get; set; } // Şifreli kart numarası
        public string EncryptedExpiryDate { get; set; } // Şifreli son kullanma tarihi
        public string EncryptedCVV { get; set; } // Şifreli CVV
        public string CardHolderName { get; set; } // Kart sahibinin adı (şifrelenmeyebilir)
    }
}
