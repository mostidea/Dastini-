using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Notification : BaseAuditableEntity
    {

        // Kullanıcı ile ilişki
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        // NotificationType ile nullable ilişki
        public Guid? DataId { get; set; }
        public Guid? OperationTypeId { get; set; }
        public OperationType? OperationType { get; set; }

    }
}
