using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class WebSiteSetting : BaseAuditableEntity
    {
        public string? Value { get; set; }
    }
}
