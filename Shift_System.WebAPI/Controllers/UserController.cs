using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ApiControllerBase
    {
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
