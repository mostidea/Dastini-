using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class TicketMarket : BaseAuditableEntity
  {
    public string? UserId { get; set; }
    public AppUser? User { get; set; }



    public string? NameSurname { get; set; }
    public string? EMail { get; set; }
    public string? Phone { get; set; }
    public string? Message { get; set; }
    public string? Subject { get; set; }

  }
}
