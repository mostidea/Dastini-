namespace Shift_System.Domain.Entities.Models
{
    public class PaymentCardCreateDto
    {
        public Guid UserId { get; set; }
        public string? CardNumber { get; set; }
        public string? ExpiryDate { get; set; }
        public string? CVV { get; set; }
        public string? CardHolderName { get; set; }
    }
}
