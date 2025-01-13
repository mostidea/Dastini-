using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModuleOfUser : BaseAuditableEntity
    {
        // AppUser ile ilişki
        public Guid? ModulePackageId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public ModulePackage? ModulePackage { get; set; } // Navigasyon özelliği

        // AppUser ile ilişki
        public string? UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public AppUser? AppUser { get; set; } // Navigasyon özelliği

        public DateTime EndDate { get; set; }

    }
}
