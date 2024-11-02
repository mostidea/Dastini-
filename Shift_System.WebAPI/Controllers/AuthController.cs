using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _AuthService;
        private readonly UserManager<AppUser> _UserManager;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _AuthService = authService;
            _UserManager = userManager;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Messages.Invalid_Input_TR);
                }
                var (status, response) = await _AuthService.Login(model);
                if (status == 0)
                {
                    return BadRequest(Messages.Login_Failed_TR);
                }

                return Ok(new { message = Messages.Token_Created_Success_TR, success = true, token = response });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpPost]
        [Route("VerifyTwoFactorToken")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyTwoFactorToken(string username, string code)
        {
            var user = await _UserManager.FindByNameAsync(username);

            if (user == null)
                return BadRequest(Messages.User_Not_Found_TR);

            // Doğrulama kodunu kontrol et
            var isValid = await _UserManager.VerifyTwoFactorTokenAsync(user, "Email", code); // "Email" burada doğrulama sağlayıcıdır
            if (!isValid)
                return BadRequest(Messages.Invalid_TwoFactor_Code_TR);

            // Kod doğrulandı, token oluşturuluyor
            var userRoles = await _UserManager.GetRolesAsync(user);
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
            }

            string token = GenerateToken(authClaims); // AuthService'deki token üretim metodunu kullanıyoruz
            return Ok(new { message = Messages.Token_Created_Success_TR, success = true, token = token });
        }
        private string GenerateToken(IEnumerable<Claim> claims)
        {
            // appsettings.json'dan TokenOptions değerlerini alma
            var tokenOptions = _configuration.GetSection("TokenOptions").Get<TokenOptionsModel>();

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.SecurityKey));
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = tokenOptions.Issuer,
                Audience = tokenOptions.Audience,
                Expires = DateTime.UtcNow.AddMinutes(tokenOptions.AccessTokenExpiration),
                SigningCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(claims)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }





        [HttpPost]
        [Route("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegistrationModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(Messages.Invalid_Input_TR);

                var (status, message) = await _AuthService.Registeration(model);
                if (status == 0)
                    return BadRequest(Messages.User_Registration_Failed_TR);

                return CreatedAtAction(nameof(Register), new { message = Messages.User_Registered_Successfully_TR });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, Messages.Unexpected_Error_TR);
            }
        }

        [HttpGet]
        [Route("GetUserInfo")]
        public async Task<IActionResult> GetUserInfo()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Kullanıcı doğrulama hatası!");

                var (status, userInfo) = await _AuthService.GetUserInfo(userId);

                if (status == 0)
                    return NotFound("Kullanıcı bulunamadı!");

                return Ok(new { success = true, data = userInfo });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.");
            }
        }

        [HttpPost]
        [Authorize]
        [Route("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Geçersiz giriş!");

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Kullanıcı doğrulama hatası!");

                var result = await _AuthService.ChangePassword(userId, model.CurrentPassword, model.NewPassword);

                if (result.Item1 == 0)
                    return BadRequest(result.Item2);

                return Ok(new { success = true, message = result.Item2 });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Authorize]
        [Route("UpdateUser")]
        public async Task<IActionResult> UpdateUser(UpdateUserModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Geçersiz giriş!");

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Kullanıcı doğrulama hatası!");

                var (status, message) = await _AuthService.UpdateUser(userId, model);

                if (status == 0)
                    return BadRequest(message);

                return Ok(new { success = true, message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }



        [HttpPost]
        [Route("UploadUserPicture")]
        public async Task<IActionResult> UploadUserPicture(IFormFile file)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Kullanıcı doğrulama hatası!");

                var (status, message, path) = await _AuthService.UploadUserPicture(userId, file);

                if (status == 0)
                    return BadRequest(message);

                return Ok(new { success = true, message, path });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Beklenmeyen bir hata oluştu: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("DeleteUserPicture")]
        public async Task<IActionResult> DeleteUserPicture()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("Kullanıcı doğrulama hatası!");

                var (status, message) = await _AuthService.DeleteUserPicture(userId);

                if (status == 0)
                    return BadRequest(message);

                return Ok(new { success = true, message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Beklenmeyen bir hata oluştu: {ex.Message}");
            }
        }


    }
}
