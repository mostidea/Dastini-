using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModulePackage : BaseAuditableEntity
    {
        public decimal Price { get; set; }
        public string? Period { get; set; }
        public ICollection<ModuleOfStore> ModuleOfStores { get; set; } = new List<ModuleOfStore>();
        public ICollection<ConfigsOfStore> ConfigsOfStores { get; set; } = new List<ConfigsOfStore>();
    }
}
