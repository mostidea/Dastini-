using Shift_System.Domain.Common;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Products.Events
{
    public class ProductCreatedEvent : BaseEvent
    {
        public Product _Product { get; }

        public ProductCreatedEvent(Product product)
        {
            _Product = product;
        }
    }
}
