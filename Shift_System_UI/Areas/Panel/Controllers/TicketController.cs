using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")] // Bu satır çok önemli!
    [Authorize(Roles = "SuperAdmin,Dealer")]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        private readonly IHubContext<NotificationHub> _HubContext;
        private readonly ITicketService _TicketService;

        public TicketController(ApplicationDbContext dbContext, IHubContext<NotificationHub> hubContext, ITicketService ticketService)
        {
            _DbContext = dbContext;
            _HubContext = hubContext;
            _TicketService = ticketService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            IQueryable<Ticket> query = _DbContext.Tickets.AsQueryable();
            if (!isSuperAdmin)
            {
                query = query.Where(x => x.UserId == _UserId);
            }
            query = query.Include(x => x.AppUser).Include(x => x.OperationType).Include(x => x.TicketAnswers);
            var _result = await query.ToListAsync();
            return View(_result);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTicketStatus(Guid ticketId, bool isApproved)
        {
            var ticket = await _DbContext.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
            ticket.UserApproved = isApproved;
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Updated_Success_TR });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            var ticket = await _DbContext.Tickets.Include(t => t.AppUser) // Ticket sahibi
    .Include(t => t.OperationType).Include(t => t.TicketAnswers) // Ticket cevapları
        .ThenInclude(a => a.User).FirstOrDefaultAsync(t => t.Id == id);
            // 🛑 Eğer kullanıcı SuperAdmin değilse, Ticket'in UserId'si ile karşılaştır
            if (!isSuperAdmin && ticket.UserId != _UserId)
            {
                return View();
            }
            return View(ticket);
        }


        [HttpPost]
        public async Task<IActionResult> AddTicketAnswer([FromForm] AddTicketAnswerDto answerDto)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            var ticket = await _DbContext.Tickets
    .Include(t => t.TicketAnswers).FirstOrDefaultAsync(t => t.Id == answerDto.TicketId);
            var newAnswer = new TicketAnswer
            {
                TicketId = answerDto.TicketId,
                UserId = _UserId,
                Message = answerDto.Message,
                CreatedDate = DateTime.Now
            };
            await _DbContext.TicketAnswers.AddAsync(newAnswer);
            string notificationUserId = isSuperAdmin ? ticket.UserId : await _DbContext.Users
    .Where(u => _DbContext.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == _DbContext.Roles.FirstOrDefault(r => r.Name == "SuperAdmin").Id))
    .Select(u => u.Id).FirstOrDefaultAsync(); // 🔥 Eğer SuperAdmin ise ticket sahibine, değilse SuperAdmin'e gönder
            var _MessageCompare = ticket.TicketNumber + " numaralı ticket yanıtlandı.";
            var _notifiDto = new Notification
            {
                Description = _MessageCompare,
                DataId = ticket.Id,
                AppUserId = notificationUserId,
                OperationTypeId = Guid.Parse(StaticValueHelpers.TicketAnsweredOperationTypeId),
            };
            await _DbContext.Notifications.AddAsync(_notifiDto);
            await _DbContext.SaveChangesAsync();
            await _HubContext.Clients.User(notificationUserId).SendAsync("ReceiveNotification", _MessageCompare);
            return Json(new { success = true, message = "Yanıt başarıyla eklendi!" });
        }


        [HttpPost]
        public async Task<IActionResult> AddTicket([FromForm] AddTicketDto ticketDto)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return await _TicketService.AddTicket(ticketDto, userId);
        }


        [HttpPost]
        public async Task<IActionResult> CloseTicket(Guid ticketId)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            var ticket = await _DbContext.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
            ticket.UserApproved = true;
            ticket.OperationTypeId = Guid.Parse(StaticValueHelpers.CloseTicketOperationTypeId);
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.TicketClosedSuccess });
        }

    }
}
