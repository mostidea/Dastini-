using System.Diagnostics;
using System.Security.Claims;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Features.Shifts.Commands;
using Shift_System.Application.Features.Shifts.Queries;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class HomeController : Controller
    {
        private readonly IMediator _Mediator;
        private readonly IUnitOfWork _UnitOfWork;
        private readonly ApplicationDbContext _DbContext;

        public HomeController(IMediator mediator, IUnitOfWork unitOfWork, ApplicationDbContext dbContext)
        {
            _Mediator = mediator;
            _UnitOfWork = unitOfWork;
            _DbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //kullanıcı eğer admin mağaza ise o bilgiler profilesayfasının altında yer alıyor.
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Stores.Include(x => x.City).Include(x => x.AppUser).Where(x => x.UserId == _Userid).FirstOrDefaultAsync();
            if (_result != null)
            {
                return View(_result);
            }
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> CheckFirstLogin()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isFirstLogin = await _DbContext.Users.Where(x => x.Id == userId && x.FirstLogin != false).FirstOrDefaultAsync();
            if (isFirstLogin != null)
            {
                return Json(true);
            }
            return Json(false);
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var checkfirstLogin = await _DbContext.Users.Where(x => x.Id == _Userid).FirstOrDefaultAsync();
            ViewBag.CheckFirstLogin = checkfirstLogin.FirstLogin;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            var _Userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var _result = await _DbContext.Notifications.Include(x => x.AppUser).Include(x => x.OperationType).Where(x => x.AppUserId == _Userid).OrderByDescending(x => x.CreatedDate).ToListAsync();
            return View(_result);
        }

        [HttpGet]
        public async Task<IActionResult> ViewDetail(Guid operationTypeId, Guid dataId, Guid notifId)
        {
            var _findType = await _DbContext.OperationTypes.FindAsync(operationTypeId);
            var _findNotifi = await _DbContext.Notifications.FindAsync(notifId);
            _findNotifi.Status = true;
            await _DbContext.SaveChangesAsync();
            if (_findType.Name == "Sipariş Tamamlandı" || _findType.Name == "Sipariş Reddedildi")
            {
                return Redirect("/Orders/DetailsById/" + _findNotifi.DataId);
            }
            else if (_findType.Name == "Talep Yanıtlandı" || _findType.Name == "Yeni Talep")
            {
                return Redirect("/Ticket/Details/" + _findNotifi.DataId);
            }
            return Redirect("");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteNotification(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notification = await _DbContext.Notifications.Include(x => x.AppUser)
                            .Include(x => x.OperationType).FirstOrDefaultAsync(x => x.Id == id && x.AppUserId == userId);
            if (notification == null)
            {
                return Json(new { succeeded = false, message = Messages.Data_Not_Found_TR });
            }
            _DbContext.Notifications.Remove(notification);
            await _DbContext.SaveChangesAsync();
            return Json(new { succeeded = true, message = Messages.Deleted_Success_TR });
        }

        [HttpGet]
        public IActionResult GetUnReadNotificationCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var count = _DbContext.Notifications.Count(x => x.AppUserId == userId && x.Status != true);
            return Json(count);
        }




        [HttpGet]
        public async Task<IActionResult> GetCities()
        {
            using (var connection = DapperContext.CreateConnection()) // Dapper kullanımı
            {
                string sql = "SELECT Id, Name FROM Cities";
                var citiesList = await connection.QueryAsync<City>(sql);

                return Json(citiesList);
            }
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                Response.Cookies.Append(
     CookieRequestCultureProvider.DefaultCookieName,
     CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
     new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(30) }
 );
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public IActionResult PaymentSuccess()
        {
            return View();
        }

        [HttpGet]
        public IActionResult PaymentFailed()
        {
            return View();
        }



        [AllowAnonymous]
        [HttpGet]
        public IActionResult Deneme()
        {
            return View();
        }












        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<IActionResult> AddShift([FromBody] CreateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetShift(Guid id)
        {
            var _shift = await _UnitOfWork.Repository<ShiftList>().GetByIdAsync(id);
            if (_shift != null)
            {
                return Json(_shift);
            }
            return BadRequest();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateShift([FromBody] UpdateShiftCommand command)
        {
            var result = await _Mediator.Send(command);
            return Json(result);
        }
        [HttpGet]
        public async Task<ActionResult> Deleteshift(Guid id)
        {
            var result = await _Mediator.Send(new DeleteShiftCommand(id));
            return Json(result);
        }
        [HttpPost]
        public async Task<ActionResult> DeleteForSelected([FromBody] List<Guid> ids)
        {
            var results = ids.Select(async id =>
            {
                var result = await _Mediator.Send(new DeleteShiftCommand(id));
                return new
                {
                    Id = id,
                    Success = result.Succeeded,
                    Message = result.Message,
                };
            }).ToList();
            var resolvedResults = await Task.WhenAll(results);
            return Json(new { success = true, results = resolvedResults });
        }
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<GetAllShiftsDto>>> GetShiftsWithPagination([FromQuery] GetShiftsWithPaginationQuery query)
        {
            var result = new GetShiftsWithPaginationValidator().Validate(query);
            return result.IsValid
                ? Json(await _Mediator.Send(query))
                : BadRequest(result.Errors.Select(x => x.ErrorMessage).ToList());
        }
        [HttpPost]
        public async Task<IActionResult> GetShiftsWithPaginationDynamic([FromBody] DynamicQuery query)
        {
            return Json(await _Mediator.Send(new GetShiftsDinamik(query)));
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(ErrorViewModel model)
        {
            return View(new ErrorViewModel { Message = model.Message, RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            //return View(new ErrorViewModel { Message = h,RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
