using Shift_System_UI.Controllers;

namespace Shift_System_UI.Models
{
    public class UserRolesEditViewModelForWeb
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public List<RoleSelectionViewModelforWeb> Roles { get; set; }
    }
}
