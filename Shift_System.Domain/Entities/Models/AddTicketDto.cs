using Microsoft.AspNetCore.Http;

namespace Shift_System.Domain.Entities.Models
{
  public class AddTicketDto
  {
    public IFormFile? File { get; set; }
    public int Subject { get; set; }
    public string? Description { get; set; }
  }

  public enum TicketSubjectType   
  {
    Order = 1,
    Payment = 2,
    ProductIssues = 3,
    GeneralSupport = 4
  }
}
