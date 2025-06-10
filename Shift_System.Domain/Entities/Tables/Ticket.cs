using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Ticket : BaseAuditableEntity
    {
        
        public Guid OperationTypeId { get; set; } 
        public OperationType OperationType { get; set; } 


        public string? UserId { get; set; }
        public AppUser? AppUser { get; set; }

            

        public bool UserApproved { get; set; }
        public string? FilePath { get; set; }
        public int? Subject { get; set; }
        public string? TicketNumber { get; set; }


        public ICollection<TicketAnswer> TicketAnswers { get; set; } = new List<TicketAnswer>();
    }
}
