using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IUserCreateService
    {
        Task<(bool Success, string Message)> CreateUserAsync(CreateUserViewModel model, string currentUsername, string currentUserId);
    }

    public class UserCreateService : IUserCreateService
    {
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;
        public UserCreateService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
        }
        public async Task<(bool Success, string Message)> CreateUserAsync(CreateUserViewModel model, string currentUsername, string currentUserId)
        {
            var superAdmin = await _UserManager.FindByNameAsync(currentUsername);
            var isNormalAdmin = await _UserManager.FindByIdAsync(currentUserId);
            bool isNotSuperAdmin = isNormalAdmin.UserName != superAdmin?.UserName;
            var existingUserByUsername = await _UserManager.FindByNameAsync(model.Username);
            if (existingUserByUsername != null)
            {
                return (false, Messages.User_Already_Exists_TR);
            }
            var existingUserByEmail = await _UserManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail != null)
            {
                return (false, Messages.Email_Already_Exists_TR);
            }
            // Telefon numarası kontrolü
            var existingUserByPhoneNumber = await _UserManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
            if (existingUserByPhoneNumber != null)
            {
                return (false, Messages.Phone_Already_Exists_TR);
            }
            var user = new AppUser
            {
                CreatedBy = isNotSuperAdmin ? Guid.Parse(currentUserId) : null,
                Status = true,
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName
            };
            var result = await _UserManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.RoleName))
                {
                    var roleExists = await _RoleManager.RoleExistsAsync(model.RoleName);
                    if (roleExists)
                    {
                        await _UserManager.AddToRoleAsync(user, model.RoleName);
                        return (true, Messages.User_Created_Successfully_TR + Messages.Role_Assigned_Successfully_TR);
                    }
                    else
                    {
                        return (true, Messages.User_Created_Successfully_TR + Messages.Role_Not_Found_TR);
                    }
                }
                else
                {
                    return (true, Messages.User_Created_Successfully_TR);
                }
            }
            else
            {
                var errorMessages = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, "Kullanıcı kaydedilemedi: " + errorMessages);
            }
        }
    }
}
