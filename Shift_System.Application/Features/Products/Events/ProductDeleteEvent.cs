using Shift_System.Domain.Common;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Products.Events
{

    public class ProductDeleteEvent : BaseEvent
    {
        public Product _Product { get; }

        public ProductDeleteEvent(Product product)
        {
            _Product = product;
        }
    }
}