using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Order : BaseAuditableEntity
    {
        public decimal TotalPrice { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public PaymentMethod? PaymentMethod { get; set; } // Navigasyon özelliği


        public string? Merchant_oid { get; set; }
        public bool? IsPaid { get; set; }

        // AppUser ile ilişki
        public string? UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        public AppUser? AppUser { get; set; } // Navigasyon özelliği

        // Siparişin Adres bilgisi ile ilişki
        public Guid? AddressId { get; set; } // Adres tablosundaki Id ile ilişkilendirilecek
        public Address? Address { get; set; } // Navigasyon özelliği


        public Guid? StoreId { get; set; }
        public Store? Store { get; set; }


        // OrderDetails ile ilişki
        public ICollection<OrderDetail>? OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
