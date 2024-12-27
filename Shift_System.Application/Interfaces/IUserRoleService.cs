using Microsoft.AspNetCore.Identity;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IUserRoleService
    {
        Task<(bool Success, string Message, object Data)> GetUserRolesAsync(Guid userId, AppUser currentUser);
    }
    public class UserRoleService : IUserRoleService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserRoleService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<(bool Success, string Message, object Data)> GetUserRolesAsync(Guid userId, AppUser currentUser)
        {
            // Kullanıcının rollerini kontrol et
            var currentRoles = await _userManager.GetRolesAsync(currentUser);
            bool isSuperAdmin = currentRoles.Contains("SuperAdmin");
            // Hedef kullanıcıyı bul
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return (false, Messages.User_Not_Found_TR, null);
            }
            var userRoles = await _userManager.GetRolesAsync(user);
            List<IdentityRole> allRoles = isSuperAdmin
                ? _roleManager.Roles.ToList()
                : _roleManager.Roles.Where(x => x.Name != "Admin" && x.Name != "SuperAdmin").ToList();
            var roles = allRoles.Select(role => new
            {
                RoleName = role.Name,
                IsSelected = userRoles.Contains(role.Name)
            }).ToList();
            return (true, Messages.Data_Listed, new { userId = user.Id, roles });
        }
    }
}
