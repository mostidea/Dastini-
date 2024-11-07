using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.DTOs.Email;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AdminController : ApiControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        public AdminController(IMediator mediator, IEmailService emailService, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _mediator = mediator;
            _emailService = emailService;
            _userManager = userManager;
            _configuration = configuration;
        }


        [HttpPost("GetShiftsWithPagination")]
        public async Task<IActionResult> GetShiftsWithPagination([FromBody] DynamicQuery query) =>
   Ok(await _mediator.Send(new GetShiftsDinamik(query)));





        [HttpPost("SendSingleEmail")]
        public async Task<IActionResult> SendSingleEmail(string emailAddress, string subject, string content)
        {
            var request = new EmailRequestDto
            {
                From = _configuration["SmtpSettings:SendMailFromAddress"],
                To = emailAddress,
                Subject = subject,
                Body = content
            };

            try
            {
                await _emailService.SendAsync(request);
                return Ok(new { success = true, message = Messages.Email_Sent_Success_TR });
            }
            catch
            {
                return Ok(new { success = false, message = Messages.Email_Sent_Failed_TR });
            }
        }

        [HttpPost("SendAllEmails")]
        public async Task<IActionResult> SendAllEmails(string subject, string content)
        {
            var allUsers = _userManager.Users.Select(u => u.Email).ToList();
            var fromAddress = _configuration["SmtpSettings:SendMailFromAddress"];

            try
            {
                await _emailService.SendToMultipleAsync(allUsers, subject, content, fromAddress);
                return Ok(new { success = true, message = Messages.Email_Sent_Success_TR });
            }
            catch
            {
                return Ok(new { success = false, message = Messages.Email_Sent_Failed_TR });
            }
        }


    }
}
