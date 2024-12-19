namespace Shift_System.Domain.Entities.Models
{
    public class UserRolesEditViewModelForWeb
    {
        public Guid UserId { get; set; }
        public string? Username { get; set; }
        public List<RoleSelectionViewModelforWeb>? Roles { get; set; }
    }
}
