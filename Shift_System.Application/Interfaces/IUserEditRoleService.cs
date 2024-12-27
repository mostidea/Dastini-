using Microsoft.AspNetCore.Identity;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IUserEditRoleService
    {
        Task<(bool Success, string Message)> EditUserRolesAsync(UserRolesEditViewModelForWeb model);
    }
    public class UserEditRoleService : IUserEditRoleService
    {
        private readonly UserManager<AppUser> _userManager;

        public UserEditRoleService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<(bool Success, string Message)> EditUserRolesAsync(UserRolesEditViewModelForWeb model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null)
            {
                return (false, Messages.User_Not_Found_TR);
            }

            if (model.Roles == null)
            {
                return (false, Messages.Invalid_Input_TR);
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();

            var rolesToAdd = selectedRoles.Except(userRoles).ToList();
            var rolesToRemove = userRoles.Except(selectedRoles).ToList();

            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

            if (addResult.Succeeded && removeResult.Succeeded)
            {
                return (true, Messages.Role_Assigned_Successfully_TR);
            }
            else
            {
                var errors = addResult.Errors.Concat(removeResult.Errors)
                                             .Select(e => e.Description)
                                             .ToList();
                var errorMessage = string.Join(" ", errors);
                return (false, Messages.Role_Assignment_Failed_TR + ": " + errorMessage);
            }
        }
    }
}
