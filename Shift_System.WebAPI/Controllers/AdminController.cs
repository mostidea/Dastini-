using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.WebAPI.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  [AllowAnonymous]
  public class AdminController : ApiControllerBase
  {
    private readonly UserManager<AppUser> _UserManager;

    public AdminController(UserManager<AppUser> userManager)
    {
      _UserManager = userManager;
    }

    [AllowAnonymous]
    [HttpPost("ForceLogoutAllUsers")]
    public async Task<IActionResult> ForceLogoutAllUsers()
    {
      var users = _UserManager.Users.ToList();
      foreach (var user in users)
      {
        await _UserManager.UpdateSecurityStampAsync(user);
      }
      return Ok();
    }


  }
}