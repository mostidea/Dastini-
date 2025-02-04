using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class TicketAnswer : BaseAuditableEntity
    {
        // Ticket yanıtını veren kişi (Admin ya da Kullanıcı olabilir)
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public string Message { get; set; }

        // Ticket ile ilişki
        public Guid TicketId { get; set; }
        public Ticket Ticket { get; set; }
    }
}