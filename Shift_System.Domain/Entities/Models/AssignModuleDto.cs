namespace Shift_System.Domain.Entities.Models
{
    public class AssignModuleDto
    {
        public Guid? Id { get; set; }
        public Guid ModuleId { get; set; }
        public string? UserId { get; set; }
    }
}
