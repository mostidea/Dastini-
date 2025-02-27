namespace Shift_System.Domain.Entities.Models
{
    public class AddFavouriteProductModel
    {
        public Guid ProductVariantId { get; set; }
        public Guid UserId { get; set; }
    }
}
