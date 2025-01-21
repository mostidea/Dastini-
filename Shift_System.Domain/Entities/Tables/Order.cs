using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Order : BaseAuditableEntity
    {
        public decimal TotalPrice { get; set; }

        public string? Merchant_oid { get; set; }
        public bool? IsPaid { get; set; }


        public Guid? StoreId { get; set; }
        public Store? Store { get; set; }

        // OrderDetails ile ilişki
        public ICollection<OrderDetail>? OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
