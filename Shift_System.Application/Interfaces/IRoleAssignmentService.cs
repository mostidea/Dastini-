using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Interfaces
{
    public interface IRoleAssignmentService
    {
        Task<RoleAssignmentViewModel> GetRoleAssignmentViewModelAsync(string superAdminUserName);
    }

    public class RoleAssignmentService : IRoleAssignmentService
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;

        public RoleAssignmentService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
        }

        public async Task<RoleAssignmentViewModel> GetRoleAssignmentViewModelAsync(string superAdminUserName)
        {
            var getsuperadmin = _UserManager.FindByNameAsync(superAdminUserName).Result.UserName;
            var model = new RoleAssignmentViewModel
            {
                Users = await _UserManager.Users.Where(x => x.UserName != getsuperadmin).ToListAsync(),
                Roles = await _RoleManager.Roles.ToListAsync(),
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