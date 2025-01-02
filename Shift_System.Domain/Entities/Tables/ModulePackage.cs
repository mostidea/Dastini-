using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModulePackage : BaseAuditableEntity
    {


        public ICollection<ModuleOfUser> ModuleOfUsers { get; set; } = new List<ModuleOfUser>();
    }
}
