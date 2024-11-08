using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Cargo : BaseAuditableEntity
    {
        public string? Name { get; set; }
        public string? Logo { get; set; }
    }
}
