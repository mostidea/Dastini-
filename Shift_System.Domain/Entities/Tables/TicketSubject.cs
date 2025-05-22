using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class TicketSubject : BaseAuditableEntity
  {
    public ICollection<TicketMarket> TicketMarkets { get; set; }
  }
}
