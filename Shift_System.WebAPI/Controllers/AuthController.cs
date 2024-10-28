using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using System.Security.Claims;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _AuthService;
        private readonly UserManager<AppUser> _UserManager;

        public AuthController(IAuthService authService, UserManager<AppUser> userManager)
        {
            _AuthService = authService;
            _UserManager = userManager;
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(Messages.Invalid_Input_TR);
                var (status, response) = await _AuthService.Login(model);
                if (status == 0)
                    return BadRequest(Messages.Login_Failed_TR);

                return Ok(new { message = Messages.Token_Created_Success_TR, success = true, token = response });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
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

                var (status, message) = await _AuthService.Registeration(model, UserRoles.User);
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
                return StatusCode(StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.");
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
