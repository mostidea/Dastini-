using Microsoft.AspNetCore.Identity;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces
{
    public interface IUserManagementService
    {
        Task<RoleAssignmentViewModel> GetUsersOfAdminAsync(AppUser currentUser, bool isSuperAdmin);
    }
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;

        public UserManagementService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
        }

        public async Task<RoleAssignmentViewModel> GetUsersOfAdminAsync(AppUser currentUser, bool isSuperAdmin)
        {
            // SuperAdmin olmayan kullanıcılar için sadece kendi oluşturdukları kullanıcıları filtrele
            var usersQuery = _UserManager.Users.Where(x => x.UserName != "superadmin_User").AsQueryable();
            if (!isSuperAdmin)
            {
                usersQuery = usersQuery.Where(x => x.CreatedBy == Guid.Parse(currentUser.Id));
            }
            var model = new RoleAssignmentViewModel
            {
                Users = usersQuery.ToList(),
                Roles = _RoleManager.Roles.ToList(),
                UserRoles = new List<UserRolesViewModel>()
            };
            foreach (var user in model.Users)
            {
                var roles = await _UserManager.GetRolesAsync(user);
                model.UserRoles.Add(new UserRolesViewModel
                {
                    Username = user.UserName,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Roles = roles.ToList()
                });
            }
            return model;
        }
    }
}
