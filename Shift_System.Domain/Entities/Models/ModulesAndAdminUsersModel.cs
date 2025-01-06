using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Domain.Entities.Models
{
    public class ModulesAndAdminUsersModel
    {
        public IEnumerable<ModulePackage>? ModulePackages { get; set; }
        public IEnumerable<AppUser>? AdminUsers { get; set; }
    }
}
