using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class SmsOTP : BaseAuditableEntity
    {
        public string? Code { get; set; }
        public string? Message { get; set; }
    }
}
