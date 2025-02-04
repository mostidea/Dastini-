using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _DbContext;
        private readonly IHubContext<NotificationHub> _HubContext;
        public TicketController(ApplicationDbContext dbContext, IHubContext<NotificationHub> hubContext)
        {
            _DbContext = dbContext;
            _HubContext = hubContext;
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
            if (ticket == null)
            {
                return Json(new { success = false, message = Messages.Data_Not_Found_TR });
            }
            ticket.UserApproved = isApproved;
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = Messages.Updated_Success_TR });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid ticketId)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            var ticket = await _DbContext.Tickets
                            .Include(t => t.AppUser) // Ticket sahibi
                            .Include(t => t.OperationType)
                            .Include(t => t.TicketAnswers) // Ticket cevapları
                                .ThenInclude(a => a.User) // Yanıtı veren kişi
                            .FirstOrDefaultAsync(t => t.Id == ticketId);
            if (!isSuperAdmin && ticket.UserId != _UserId)
            {
                return Forbid();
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
    .Select(u => u.Id)
    .FirstOrDefaultAsync(); // 🔥 Eğer SuperAdmin ise ticket sahibine, değilse SuperAdmin'e gönder
            var _MessageCompare = ticket.TicketNumber + " numaralı ticket yanıtlandı.";
            var _notifiDto = new Notification
            {
                Description = _MessageCompare,
                AppUserId = notificationUserId,
                OperationTypeId = Guid.Parse("278a2e33-8ba7-465f-a478-08dd4054b2a4"),
            };
            await _DbContext.Notifications.AddAsync(_notifiDto);
            await _DbContext.SaveChangesAsync();
            await _HubContext.Clients.User(notificationUserId).SendAsync("ReceiveNotification", _MessageCompare);
            return Json(new { success = true, message = "Yanıt başarıyla eklendi!" });
        }

        [HttpPost]
        public async Task<IActionResult> AddTicket([FromForm] AddTicketDto ticketDto)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string filePath = null;
            var uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "tickets");
            if (!Directory.Exists(uploadsFolderPath))
            {
                Directory.CreateDirectory(uploadsFolderPath);
            }
            if (ticketDto.File != null && ticketDto.File.Length > 0)
            {
                string uniqueFileName = $"{Guid.NewGuid()}_{ticketDto.File.FileName}";
                filePath = Path.Combine(uploadsFolderPath, uniqueFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ticketDto.File.CopyToAsync(stream);
                }
                filePath = $"/uploads/tickets/{uniqueFileName}";
            }
            string ticketNumber = DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(100000, 999999);
            var newTicket = new Ticket
            {
                Subject = ticketDto.Subject,
                Description = ticketDto.Description,
                UserId = _UserId,
                OperationTypeId = Guid.Parse("4a34ae67-9b15-4cb7-a477-08dd4054b2a4"),
                CreatedDate = DateTime.Now,
                FilePath = filePath,
                UserApproved = false,
                TicketNumber = ticketNumber
            };
            await _DbContext.Tickets.AddAsync(newTicket);
                        var superAdmin = await _DbContext.Users.FirstOrDefaultAsync(u => u.UserName == "superadmin_User");
            if (superAdmin != null)
            {
                var _MessageCompare = ticketNumber + " numaralı ticket oluşturuldu.";
                var _notifiDto = new Notification
                {
                    Description = _MessageCompare,
                    AppUserId = superAdmin.Id,
                    OperationTypeId = Guid.Parse("278a2e33-8ba7-465f-a478-08dd4054b2a4"),
                };
                await _DbContext.Notifications.AddAsync(_notifiDto);
                await _DbContext.SaveChangesAsync();
                await _HubContext.Clients.User(superAdmin.Id).SendAsync("ReceiveNotification", _MessageCompare);
            }
            return Json(new { success = true, message = Messages.Added_Success_TR });
        }

        [HttpPost]
        public async Task<IActionResult> CloseTicket(Guid ticketId)
        {
            string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isSuperAdmin = User.IsInRole("SuperAdmin");
            var ticket = await _DbContext.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
            ticket.UserApproved = true;
            ticket.OperationTypeId = Guid.Parse("89dbd569-4806-47a1-837b-88e741bc2338");
            await _DbContext.SaveChangesAsync();
            return Json(new { success = true, message = "Talep başarıyla kapatıldı!" });
        }

    }
}
