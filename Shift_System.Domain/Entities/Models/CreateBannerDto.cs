using Microsoft.AspNetCore.Http;

namespace Shift_System.Domain.Entities.Models
{
    public class CreateBannerDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; }
    }

    public class UpdateBannerDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
