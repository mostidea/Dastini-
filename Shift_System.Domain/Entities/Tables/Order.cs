using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Order : BaseAuditableEntity
    {

        public decimal TotalPrice { get; set; }
        public Guid PaymentMethodId { get; set; }





    }
}
