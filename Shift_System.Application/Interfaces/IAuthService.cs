using Microsoft.AspNetCore.Http;
using Shift_System.Domain.Entities.Models;

namespace Shift_System.Application.Interfaces
{
    public interface IAuthService
    {
        //Task<(int, string)> Registeration(RegistrationModel model, string role);
        Task<(int, string)> Registeration(RegistrationModel model);
        Task<(int, string)> Login(LoginModel model);
        Task<(int, UserInfoModel)> GetUserInfo(string userId);
        Task<(int, string)> ChangePassword(string userId, string currentPassword, string newPassword);
        Task<(int, string)> UpdateUser(string userId, UpdateUserModel model);
        Task<(int, string, string)> UploadUserPicture(string userId, IFormFile file);
        Task<(int, string)> DeleteUserPicture(string userId);
    }
}

