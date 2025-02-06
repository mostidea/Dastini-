using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Order : BaseAuditableEntity
    {
        public decimal TotalPriceVatFree { get; set; }
        public decimal TotalPrice { get; set; }
        public string? RejectedAnswer { get; set; }

        public string? OrderNumber { get; set; }
        public bool? IsPaid { get; set; }

        public Guid? StoreId { get; set; }
        public Store? Store { get; set; }

        public Guid? OperationTypeId { get; set; }
        public OperationType? OperationType { get; set; }

        // OrderDetails ile ilişki
        public ICollection<OrderDetail>? OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
