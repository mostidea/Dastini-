using Shift_System.Domain.Common;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Products.Events
{
    public class ProductCreatedEvent : BaseEvent
    {
        public Product product { get; }

        public ProductCreatedEvent(Product product)
        {
            this.product = product;
        }
    }
}
