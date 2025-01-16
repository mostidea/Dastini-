using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ConfigsOfStore : BaseAuditableEntity
    {
        public string? APIURL { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Key { get; set; }

        public Guid ModulePackageId { get; set; }
        public ModulePackage ModulePackage { get; set; }

        public Guid StoreId { get; set; }
        public Store Store { get; set; }
    }
}
