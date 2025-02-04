using Microsoft.AspNetCore.Http;

namespace Shift_System.Domain.Entities.Models
{
    public class AddTicketDto
    {
        public IFormFile File { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
    }
}
