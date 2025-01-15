using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModuleOfStore : BaseAuditableEntity
    {
        // AppUser ile ilişki
        public Guid? ModulePackageId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public ModulePackage? ModulePackage { get; set; } // Navigasyon özelliği

        public Guid StoreId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public Store Store { get; set; } // Navigasyon özelliği

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
