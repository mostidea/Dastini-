namespace Shift_System.Domain.Entities.Models
{
    public class StoreDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
    }
}
