using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class NotificationType : BaseAuditableEntity
    {
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    }
}
