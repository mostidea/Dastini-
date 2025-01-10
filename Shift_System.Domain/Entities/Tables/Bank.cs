using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Bank : BaseAuditableEntity
    {
        public string? ApiKey { get; set; }
        public string? ApiUrl { get; set; }
        public string? AccountNumber { get; set; }
        public string? IBAN { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
    }
}
