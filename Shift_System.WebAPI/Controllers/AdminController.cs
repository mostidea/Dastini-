using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AdminController : ApiControllerBase
    {
        private readonly ApplicationDbContext _Dbcontext;
        private readonly EncryptionHelper _EncryptionHelper;

        public AdminController(ApplicationDbContext dbcontext, EncryptionHelper encryptionHelper)
        {
            _Dbcontext = dbcontext;
            _EncryptionHelper = encryptionHelper;
        }

        [HttpPost("AddLicence")]
        public async Task<IActionResult> AddLicence([FromQuery] Guid _storeid, [FromQuery] string _licencekey)
        {
            var _findLicence = await _Dbcontext.StoresLicences.FirstOrDefaultAsync(x => x.StoreId == _storeid);
            var dto = new StoresLicence
            {
                LicenceKey = _EncryptionHelper.Encrypt(_licencekey),
                StoreId = _storeid
            };
            if (_findLicence == null)
            {
                await _Dbcontext.AddAsync(dto);
                await _Dbcontext.SaveChangesAsync();
                return Ok(Messages.Added_Success_TR);
            }
            return Ok(Messages.Operation_Failed_TR);
        }

        [HttpGet("GetLicenceByStoreId")]
        public async Task<IActionResult> GetLicenceByStoreId([FromQuery] Guid _storeid)
        {
            var _find = await _Dbcontext.StoresLicences.FirstOrDefaultAsync(x => x.StoreId == _storeid);
            var _hashed = _EncryptionHelper.Decrypt(_find.LicenceKey);
            return Ok(_hashed);
        }

        [HttpPost("barcodesales")]
        public async Task<IActionResult> HandleBarcode([FromHeader(Name = "storeid")] Guid storeId, [FromHeader(Name = "licencekey")] string apiKey, [FromBody] List<BarcodeRequestDto> requestDtos)
        {
            var encryptedKey = _EncryptionHelper.Encrypt(apiKey);

            var licence = await _Dbcontext.StoresLicences
                .FirstOrDefaultAsync(x => x.StoreId == storeId && x.LicenceKey == encryptedKey);

            if (licence == null)
            {
                return Unauthorized(Messages.LicenceFailed + " " + Messages.Operation_Failed_TR);
            }

            using var transaction = await _Dbcontext.Database.BeginTransactionAsync();
            try
            {
                //var failedProducts = new List<Guid>();
                //foreach (var requestDto in requestDtos)
                //{
                //    var _product = await _Dbcontext.Products.FirstOrDefaultAsync(x => x.Id == requestDto.ProductId);
                //    if (_product == null)
                //    {
                //        failedProducts.Add(requestDto.ProductId);
                //        continue;
                //    }
                //    _product.Description = "satıldı";
                //    _Dbcontext.Update(_product);
                //}
                //await _Dbcontext.SaveChangesAsync();
                //await transaction.CommitAsync();
                //if (failedProducts.Any())
                //{
                //    return Ok(new
                //    {
                //        message = Messages.Data_Not_Found_TR,
                //        failedProducts
                //    });
                //}
                return Ok("Barkodlar okutuldu satış yapıldı ve ürünler mağazanın stoğundan düşürüldü.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = Messages.Operation_Failed_TR, error = ex.Message });
            }
        }

        public class BarcodeRequestDto
        {
            public Guid ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

    }
}



//[HttpGet("GetPaymentCard/{id}")]
//public async Task<IActionResult> GetPaymentCard(Guid id)
//{
//    var paymentCard = await _DbContext.PaymentCards.FindAsync(id);
//    var decryptedCard = new
//    {
//        CardNumber = _EncryptionHelper.Decrypt(paymentCard.CardNumber),
//        ExpiryDate = _EncryptionHelper.Decrypt(paymentCard.ExpiryDate),
//        CVV = _EncryptionHelper.Decrypt(paymentCard.CVV),
//        CardHolderName = _EncryptionHelper.Decrypt(paymentCard.HolderName)
//    };
//    return Ok(decryptedCard);
//}

//[HttpPost("AddPaymentCard")]
//public async Task<IActionResult> AddPaymentCard([FromBody] PaymentCardCreateDto paymentCardDto)
//{
//    var paymentCard = new PaymentCard
//    {
//        CardNumber = _EncryptionHelper.Encrypt(paymentCardDto.CardNumber),
//        ExpiryDate = _EncryptionHelper.Encrypt(paymentCardDto.ExpiryDate),
//        CVV = _EncryptionHelper.Encrypt(paymentCardDto.CVV),
//        HolderName = _EncryptionHelper.Encrypt(paymentCardDto.CardHolderName)
//    };
//    var _result = await _PaymentCardService.AddAsync(paymentCard);
//    return Ok(_result);
//}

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
