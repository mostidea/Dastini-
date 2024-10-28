using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shift_System.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AuthService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task<(int, string)> Registeration(RegistrationModel model, string role)
        {
            var userExists = await userManager.FindByNameAsync(model.Username);
            if (userExists != null)
                return (0, "User already exists");

            AppUser user = new()
            {
                Email = model.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Username,
                FullName = model.Name
            };

            var createUserResult = await userManager.CreateAsync(user, model.Password);
            if (!createUserResult.Succeeded)
                return (0, "User creation failed! Please check user details and try again.");

            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

            if (await roleManager.RoleExistsAsync(UserRoles.User))
                await userManager.AddToRoleAsync(user, role);

            return (1, "User created successfully!");
        }

        public async Task<(int, string)> Login(LoginModel model)
        {
            var user = await userManager.FindByNameAsync(model.Username);

            if (user == null)
                return (0, "Invalid username");

            if (!await userManager.CheckPasswordAsync(user, model.Password))
                return (0, "Invalid password");

            var userRoles = await userManager.GetRolesAsync(user);
            var authClaims = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, user.Id),
               new (ClaimTypes.Name, user.UserName),
               new (ClaimTypes.Email, user.Email),
               new (ClaimTypes.GivenName, user.FullName),
                new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new(ClaimTypes.Role, userRole));
                //authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                //MicroService role bazlı erişim için
                //authClaims.Add(new Claim("Role", userRole));
            }

            string token = GenerateToken(authClaims);
            return (1, token);
        }

        private string GenerateToken(IEnumerable<Claim> claims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ByYM000OLlMQG6VVVp1OH7Xzyr7gHuw1qvUC5dcGt3SNM"));
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                //Issuer = "https://localhost:7157",
                //Audience = "https://localhost:7157",
                Issuer = "http://104.247.163.183:7080",
                Audience = "http://104.247.163.183:7080",
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(claims)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        public async Task<(int, string)> UpdateUser(string userId, UpdateUserModel model)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, "Kullanıcı bulunamadı!");

            user.FullName = $"{model.FirstName} {model.LastName}";
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Kullanıcı bilgileri güncellenemedi: {errors}");
            }

            return (1, "Kullanıcı bilgileri başarıyla güncellendi.");
        }


        public async Task<(int, string)> ChangePassword(string userId, string currentPassword, string newPassword)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, "Kullanıcı bulunamadı!");

            var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (0, $"Şifre değişikliği başarısız: {errors}");
            }

            return (1, "Şifre başarıyla değiştirildi!");
        }



        public async Task<(int, UserInfoModel)> GetUserInfo(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return (0, null);

            var userInfo = new UserInfoModel
            {
                FirstName = user.FullName.Split(' ')[0],
                LastName = user.FullName.Split(' ')[1],
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return (1, userInfo);
        }

    }
}