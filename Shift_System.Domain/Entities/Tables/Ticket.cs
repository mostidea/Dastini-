using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Ticket : BaseAuditableEntity
    {
        // İşlem Tipi ile ilişki
        public Guid OperationTypeId { get; set; } // Nullable Foreign Key
        public OperationType OperationType { get; set; } // Navigation Property


        public string? UserId { get; set; }
        public AppUser? AppUser { get; set; }


        

        public bool UserApproved { get; set; }
        public string? FilePath { get; set; }
        public string? Subject { get; set; }
        public string? TicketNumber { get; set; }


        public ICollection<TicketAnswer> TicketAnswers { get; set; } = new List<TicketAnswer>();
    }
}
