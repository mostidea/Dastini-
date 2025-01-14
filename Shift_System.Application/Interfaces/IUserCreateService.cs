using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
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
        private readonly IUnitOfWork _UnitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;
        public UserCreateService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IUnitOfWork unitOfWork)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
            _UnitOfWork = unitOfWork;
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
                    }
                }
                if (model.IsStore == true)
                {
                    var store = new Store
                    {
                        City = model.City,
                        UserId = user.Id,
                        TaxNumber = model.TaxNumber,
                        Name = model.StoreName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        TaxOffice = model.TaxOffice,
                        PostalCode = model.PostalCode,
                    };
                    await _UnitOfWork.Repository<Store>().AddAsync(store);
                    await _UnitOfWork.Save(new CancellationToken());
                }
                return (true, Messages.User_Created_Successfully_TR);
            }
            else
            {
                var errorMessages = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, "Kullanıcı kaydedilemedi: " + errorMessages);
            }
        }
    }
}
