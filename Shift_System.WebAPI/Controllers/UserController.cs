using System.Security.Claims;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Addresses.Queries;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ApiControllerBase
    {

        private readonly IMediator _Mediator;

        public UserController(IMediator mediator)
        {
            _Mediator = mediator;
        }

        [HttpGet("GetUserAddresses")]
        public async Task<IActionResult> GetUserAddresses()
        {
            var _UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var addressesQuery = new GetUserAddressesQuery
            {
                UserId = _UserId
            };
            var _result = await _Mediator.Send(addressesQuery);
            return Ok(_result);
        }

        [HttpGet]
        [Route("TwoFactorEnabled")]
        public IActionResult TwoFactorEnabled()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized("Kullanıcı doğrulanamadı.");
            }
            using var _cnn = DapperContext.CreateConnection();
            string query = @"Update AspNetUsers set TwoFactorEnabled = 1 Where Id = @UserId";
            var parameters = new { UserId = userId };
            var affectedRows = _cnn.Execute(query, parameters);
            if (affectedRows > 0)
            {
                return Ok(new { success = true, message = Messages.Two_Factor_Enabled_TR });
            }
            return BadRequest(Messages.Operation_Failed_TR);
        }

        [HttpGet]
        [Route("TwoFactorDisabled")]
        public IActionResult TwoFactorDisabled()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(Messages.User_Not_Found_TR);
            }
            using var _cnn = DapperContext.CreateConnection();
            string query = @"Update AspNetUsers set TwoFactorEnabled = 0 Where Id = @UserId";
            var parameters = new { UserId = userId };
            var affectedRows = _cnn.Execute(query, parameters);
            if (affectedRows > 0)
            {
                return Ok(new { success = true, message = Messages.Two_Factor_Disabled_TR });
            }
            return BadRequest(Messages.Updated_Failed_TR);
        }

        [HttpGet]
        [Route("GetMyUserID")]
        public IActionResult GetMyUserID()
        {
            return Ok(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpGet]
        [Route("GetMyUserName")]
        public IActionResult GetMyUserName()
        {
            return Ok(User.FindFirstValue(ClaimTypes.Name));
        }

        [HttpGet]
        [Route("GetMyEmail")]
        public IActionResult GetMyEmail()
        {
            return Ok(User.FindFirstValue(ClaimTypes.Email));
        }

        [HttpGet]
        [Route("GetMyFullName")]
        public IActionResult GetMyFullName()
        {
            return Ok(User.FindFirstValue(ClaimTypes.GivenName));
        }
    }
}
