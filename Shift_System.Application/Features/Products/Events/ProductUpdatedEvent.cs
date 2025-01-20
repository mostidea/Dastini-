using Shift_System.Domain.Common;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Products.Events
{
    public class ProductUpdatedEvent : BaseEvent
    {
        public Product _product { get; }

        public ProductUpdatedEvent(Product product)
        {
            _product = product;
        }
    }
}
