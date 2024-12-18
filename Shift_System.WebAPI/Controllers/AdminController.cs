using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
        private readonly ApplicationDbContext _DbContext;
        private readonly UserManager<AppUser> _UserManager;

        public AdminController(UserManager<AppUser> userManager, ApplicationDbContext dbContext)
        {
            _UserManager = userManager;
            _DbContext = dbContext;
        }

        //     [HttpPost("GetShiftsWithPagination")]
        //     public async Task<IActionResult> GetShiftsWithPagination([FromBody] DynamicQuery query) =>
        //Ok(await _Mediator.Send(new GetShiftsDinamik(query)));

        //[HttpPost("SendSingleEmail")]
        //public async Task<IActionResult> SendSingleEmail(string emailAddress, string subject, string content)
        //{
        //    var request = new EmailRequestDto
        //    {
        //        From = _Configuration["SmtpSettings:SendMailFromAddress"],
        //        To = emailAddress,
        //        Subject = subject,
        //        Body = content
        //    };

        //    try
        //    {
        //        await _EmailService.SendAsync(request);
        //        return Ok(new { success = true, message = Messages.Email_Sent_Success_TR });
        //    }
        //    catch
        //    {
        //        return Ok(new { success = false, message = Messages.Email_Sent_Failed_TR });
        //    }
        //}

        //[HttpPost("SendAllEmails")]
        //public async Task<IActionResult> SendAllEmails(string subject, string content)
        //{
        //    var allUsers = _UserManager.Users.Select(u => u.Email).ToList();
        //    var fromAddress = _Configuration["SmtpSettings:SendMailFromAddress"];
        //    try
        //    {
        //        await _EmailService.SendToMultipleAsync(allUsers, subject, content, fromAddress);
        //        return Ok(new { success = true, message = Messages.Email_Sent_Success_TR });
        //    }
        //    catch
        //    {
        //        return Ok(new { success = false, message = Messages.Email_Sent_Failed_TR });
        //    }
        //}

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

        //[HttpPost("SendSms")]
        ////public async Task<IActionResult> SendDynamicSms([FromQuery] CreateAssignCommand command)
        //public async Task<IActionResult> SendSms()
        //{
        //    var _Smsmodel = new SmsSendModel()
        //    {
        //        PhoneNumber = "5331998729",
        //        Message = "deneme!",
        //    };
        //    await _SmsService.SendSmsAsync(_Smsmodel);
        //    //var response = await _mediator.Send(command);
        //    return Ok(Messages.New_Message_Notification_TR);
        //}


        //[HttpGet("GetProducts")]
        //public async Task<IActionResult> GetProducts()
        //{
        //    var _UserId = Guid.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var getAllProductsQuery = new GetAllProductsQuery();
        //    getAllProductsQuery.UserId = _UserId;
        //    var resultData = await _mediator.Send(getAllProductsQuery);
        //    return Ok(resultData);
        //}


        [HttpPost]
        public async Task<IActionResult> AddWarehouse(WarehouseAddModel _warehouse)
        {
            var user = await _UserManager.GetUserAsync(User);
            var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
            var warehouse = new Warehouse
            {
                Name = _warehouse.Name,
                CreatedBy = isAdmin ? Guid.Parse(user.Id) : null,
                Description = _warehouse.Description,
            };
            await _DbContext.Warehouses.AddAsync(warehouse);
            await _DbContext.SaveChangesAsync();
            return Ok(Messages.Added_Success_TR);
        }



    }
}