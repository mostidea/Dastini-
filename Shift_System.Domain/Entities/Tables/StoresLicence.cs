using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class StoresLicence : BaseAuditableEntity
    {
        public Guid StoreId { get; set; }
        public string? LicenceKey { get; set; }
        public string? Type { get; set; }
    }
}
