using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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
            if (!ModelState.IsValid) return BadRequest(Messages.Invalid_Input_TR);

            var (status, response) = await _AuthService.Login(model);
            return status switch
            {
                0 => BadRequest(new { success = false, message = Messages.User_Not_Found_TR }),
                1 => BadRequest(new { success = false, message = Messages.Account_Not_Activated_TR }),
                2 => BadRequest(new { success = false, message = Messages.Password_Failed_TR }),
                3 => Ok(new { success = true, message = Messages.TwoFactor_Code_Sent_TR }),
                4 => Ok(new { success = true, message = Messages.Token_Created_Success_TR, token = response }),
                _ => BadRequest(Messages.Login_Failed_TR)
            };
        }

        [HttpPost]
        [Route("VerifyTwoFactorToken")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyTwoFactorToken(string username, string code)
        {
            var user = await _UserManager.FindByNameAsync(username);
            if (user == null) return BadRequest(Messages.User_Not_Found_TR);

            var isValid = await _UserManager.VerifyTwoFactorTokenAsync(user, "Email", code);
            if (!isValid) return BadRequest(Messages.Invalid_TwoFactor_Code_TR);

            var userRoles = await _UserManager.GetRolesAsync(user);
            var authClaims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.GivenName, user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            authClaims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            string token = _AuthService.GenerateToken(authClaims);
            return Ok(new { message = Messages.Token_Created_Success_TR, success = true, token });
        }






        [HttpPost]
        [Route("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegistrationModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = Messages.Invalid_Input_TR });
                }

                var (status, message) = await _AuthService.Registeration(model);

                switch (status)
                {
                    case 0:
                        return BadRequest(new { success = false, message = Messages.User_Already_Exists_TR }); // Kullanıcı adı zaten var
                    case 1:
                        return BadRequest(new { success = false, message = Messages.Email_Already_Exists_TR }); // E-posta zaten var
                    case 2:
                        return BadRequest(new { success = false, message = Messages.Phone_Already_Exists_TR }); // Telefon numarası zaten var
                    case 3:
                        return BadRequest(new { success = false, message = message }); // Kullanıcı oluşturma başarısız
                    case 4:
                        return CreatedAtAction(nameof(Register), new { success = true, message = Messages.User_Created_Successfully_TR }); // Başarılı kayıt
                    default:
                        return BadRequest(new { success = false, message = Messages.User_Registration_Failed_TR }); // Genel hata durumu
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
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
                    return Unauthorized(Messages.User_Verification_Error_TR);

                var (status, userInfo) = await _AuthService.GetUserInfo(userId);

                if (status == 0)
                    return NotFound(Messages.User_Not_Found_TR);

                return Ok(new { success = true, data = userInfo });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, Messages.Unexpected_Error_TR);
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
