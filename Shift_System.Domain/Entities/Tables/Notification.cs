using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Notification : BaseAuditableEntity
    {

        // Kullanıcı ile ilişki
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }


        // NotificationType ile nullable ilişki
        public Guid? NotificationTypeId { get; set; }
        public NotificationType? NotificationType { get; set; }

    }
}
