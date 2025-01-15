using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Payments;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [AllowAnonymous]
    public class AdminController : ApiControllerBase
    {
        private readonly ApplicationDbContext _DbContext;
        private readonly EncryptionHelper _EncryptionHelper;
        private readonly IPaymentCardService _PaymentCardService;

        public AdminController(ApplicationDbContext context, EncryptionHelper encryptionHelper, IPaymentCardService paymentCardService)
        {
            _DbContext = context;
            _EncryptionHelper = encryptionHelper;
            _PaymentCardService = paymentCardService;
        }

        [HttpGet("GetPaymentCard/{id}")]
        public IActionResult GetPaymentCard(Guid id)
        {
            var paymentCard = _DbContext.PaymentCards.Find(id);
            if (paymentCard == null)
                return NotFound("Payment card not found.");
                        var decryptedCard = new
            {
                CardNumber = _EncryptionHelper.Decrypt(paymentCard.EncryptedCardNumber),
                ExpiryDate = _EncryptionHelper.Decrypt(paymentCard.EncryptedExpiryDate),
                CVV = _EncryptionHelper.Decrypt(paymentCard.EncryptedCVV),
                CardHolderName = paymentCard.CardHolderName
            };
            return Ok(decryptedCard);
        }

        [HttpPost("AddPaymentCard")]
        public async Task<IActionResult> AddPaymentCard([FromBody] PaymentCardCreateDto paymentCardDto)
        {
            if (paymentCardDto == null)
                return BadRequest("Invalid payment card data.");
                        var paymentCard = new PaymentCard
            {
                EncryptedCardNumber = _EncryptionHelper.Encrypt(paymentCardDto.CardNumber),
                EncryptedExpiryDate = _EncryptionHelper.Encrypt(paymentCardDto.ExpiryDate),
                EncryptedCVV = _EncryptionHelper.Encrypt(paymentCardDto.CVV),
                CardHolderName = paymentCardDto.CardHolderName
            };
                        var _result = await _PaymentCardService.AddAsync(paymentCard);
            //await _DbContext.PaymentCards.AddAsync(paymentCard);
            //await _DbContext.SaveChangesAsync();
                        return Ok("Payment card saved successfully.");
        }

    }
}



//[HttpGet]
//public async Task<IActionResult> GetAdd()
//{
//    var userlogdto = new UserLog()
//    {
//        UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
//        OperationTypeId = Guid.Parse("b7005cc9-4b90-4ff2-71d5-08dd1ddab21a")
//    };
//    var resultdata = await _userLogSaveService.SaveLog(userlogdto);
//    return Ok(resultdata);
//}


//[HttpPost("GetShiftsWithPagination")]
//public async Task<IActionResult> GetShiftsWithPagination([FromBody] DynamicQuery query)
//{
//    return Ok(await _Mediator.Send(new GetShiftsDinamik(query)));
//}

//[HttpGet]
//public async Task<IActionResult> Index()
//{
//    var user = await _UserManager.GetUserAsync(User);
//    var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
//    var result = await _WarehouseSalesReportService.GetWarehouseSalesReportAsync(Guid.Parse(user.Id), isAdmin);
//    if (result.Succeeded)
//        return Ok(result);
//    else
//        return Ok(result);
//}

//[HttpGet]
//public async Task<IActionResult> Get()
//{
//    var user = await _UserManager.GetUserAsync(User);
//    var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("SuperAdmin");
//    if (isAdmin)
//    {
//        return Ok("SuperAdmin");
//    }
//    return Ok("not");
//}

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

//[HttpPost]
//public async Task<IActionResult> AddWarehouse(WarehouseAddModel _warehouse)
//{
//    var user = await _UserManager.GetUserAsync(User);
//    var isAdmin = (await _UserManager.GetRolesAsync(user)).Contains("Admin");
//    var warehouse = new Warehouse
//    {
//        Name = _warehouse.Name,
//        CreatedBy = isAdmin ? Guid.Parse(user.Id) : null,
//        Description = _warehouse.Description,
//    };
//    await _DbContext.Warehouses.AddAsync(warehouse);
//    await _DbContext.SaveChangesAsync();
//    return Ok(Messages.Added_Success_TR);
//}
