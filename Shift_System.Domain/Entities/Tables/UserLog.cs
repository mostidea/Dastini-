using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class UserLog : BaseAuditableEntity
    {

        // AppUser ile ilişki
        public Guid? OperationTypeId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public OperationType? OperationType { get; set; } // Navigasyon özelliği



        // AppUser ile ilişki
        public string? UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public AppUser? AppUser { get; set; } // Navigasyon özelliği


    }
}
