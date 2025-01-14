using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModulePackage : BaseAuditableEntity
    {

        public ICollection<ModuleOfStore> ModuleOfStores { get; set; } = new List<ModuleOfStore>();
    }
}
