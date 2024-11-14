using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Address : BaseAuditableEntity
    {




        // AppUser ile ilişki
        public string UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public AppUser AppUser { get; set; } // Navigasyon özelliği



        // OrderDetails ile ilişki
        public Order Order { get; set; } // Bire-bir ilişki için navigasyon özelliği

    }
}
