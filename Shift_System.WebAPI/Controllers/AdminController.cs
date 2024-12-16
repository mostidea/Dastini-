using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.DTOs.Email;
using Shift_System.Application.Features.Assignments.Commands;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AdminController : ApiControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _SmsService; private readonly ApplicationDbContext _DbContext;
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        public AdminController(IMediator mediator, IEmailService emailService, UserManager<AppUser> userManager, IConfiguration configuration, ISmsService smsService, ApplicationDbContext dbContext)
        {
            _mediator = mediator;
            _emailService = emailService;
            _userManager = userManager;
            _configuration = configuration;
            _SmsService = smsService;
            _DbContext = dbContext;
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

        //[AllowAnonymous]
        //[HttpPost("SendDynamicSms")]
        //public async Task<IActionResult> SendDynamicSms([FromBody] List<SmsMessage> messages)
        //{
        //    var result = await _SmsService.SendDynamicSmsAsync(messages);
        //    if (result)
        //    {
        //        return Ok(new { success = true, message = "SMS başarıyla gönderildi." });
        //    }
        //    return Ok("HATALI.");
        //}

        //string user = _configuration["SmsSettings:User"];
        //string password = _configuration["SmsSettings:Password"];

        [AllowAnonymous]
        [HttpPost("SendSms")]
        //public async Task<IActionResult> SendDynamicSms([FromQuery] CreateAssignCommand command)
        public async Task<IActionResult> SendSms()
        {
            var _Smsmodel = new SmsSendModel()
            {
                PhoneNumber = "5331998729",
                Message = "Siparis Olusturuldu!",
            };
            await _SmsService.SendSmsAsync(_Smsmodel);
            //var response = await _mediator.Send(command);
            return Ok(Messages.New_Message_Notification_TR);
        }




        [HttpGet("Index")]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var getWarehouse = await _DbContext.Warehouses.Select(x => new
            {
                x.Id,
                x.Name,
                x.Status,
                x.IsDeleted,
                x.Description
            })
    .ToListAsync();
            return Ok(getWarehouse);
        }

        [HttpPost("AddWarehouse")]
        [AllowAnonymous]
        public async Task<IActionResult> AddWarehouse(WarehouseAddModel _warehouse)
        {
            //var userid = Guid.Parse(_UserManager.GetUserAsync(User).Result.Id);
            var userid = Guid.Parse("f4bc4cca-05a0-425d-ac3c-61f471673417");
            var warehouse = new Warehouse
            {
                Name = _warehouse.Name,
                CreatedBy = userid,
                Description = _warehouse.Description,
            };
            await _DbContext.Warehouses.AddAsync(warehouse);
            await _DbContext.SaveChangesAsync();
            return Ok(true);
        }




    }
}
