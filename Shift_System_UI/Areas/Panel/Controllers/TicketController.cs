using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application;
using Shift_System.Application.DTOs.Email;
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
    private readonly IEmailService _EmailService;
    public TicketController(ApplicationDbContext dbContext, IHubContext<NotificationHub> hubContext, ITicketService ticketService, IEmailService emailService)
    {
      _DbContext = dbContext;
      _HubContext = hubContext;
      _TicketService = ticketService;
      _EmailService = emailService;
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
      var _result = await query.OrderByDescending(x => x.CreatedDate).Select(x => new TicketListDto
      {
        Id = x.Id,
        TicketNumber = x.TicketNumber,
        Subject = x.Subject,
        CreatedDate = x.CreatedDate.Value,
        UserApproved = x.UserApproved
      }).ToListAsync();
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
      var ticket = await _DbContext.Tickets.Include(t => t.AppUser).Include(t => t.OperationType).Include(t => t.TicketAnswers).ThenInclude(a => a.User).FirstOrDefaultAsync(t => t.Id == id);
      if (!isSuperAdmin && ticket.UserId != _UserId)
      {
        return View();
      }
      ticket.TicketAnswers = ticket.TicketAnswers.OrderByDescending(a => a.CreatedDate).ToList();
      return View(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> AddTicketAnswer([FromForm] AddTicketAnswerDto answerDto)
    {
      string _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      bool isSuperAdmin = User.IsInRole("SuperAdmin");
      var ticket = await _DbContext.Tickets.Include(t => t.TicketAnswers).FirstOrDefaultAsync(t => t.Id == answerDto.TicketId);
      var newAnswer = new TicketAnswer
      {
        TicketId = answerDto.TicketId,
        UserId = _UserId,
        Message = answerDto.Message,
        CreatedDate = DateTime.Now
      };
      await _DbContext.TicketAnswers.AddAsync(newAnswer);
      string notificationUserId = isSuperAdmin ? ticket.UserId : await _DbContext.Users.Where(u => _DbContext.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == _DbContext.Roles.FirstOrDefault(r => r.Name == "SuperAdmin").Id))
.Select(u => u.Id).FirstOrDefaultAsync();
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

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Market()
    {
      var tickets = await _DbContext.TicketMarkets.Include(x => x.Subject).Include(x => x.User).OrderByDescending(x => x.CreatedDate).Select(x => new TicketMarketListDto
      {
        Id = x.Id,
        Slug = x.Slug,
        SubjectName = x.Subject.Name,
        UserName = x.User.UserName,
        NameSurname = x.NameSurname,
        EMail = x.EMail,
        Phone = x.Phone,
        CreatedDate = x.CreatedDate,
        Status = x.Status.Value,
        Message = x.Message,
        Description = x.Description
      }).ToListAsync();
      return View(tickets);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> CloseTicketMarket([FromBody] CloseTicketDto dto)
    {
      var ticket = await _DbContext.TicketMarkets.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == dto.Id);
      if (ticket == null)
        return Json(new { success = false, message = "Ticket bulunamadı." });
      if (ticket.Status == true)
        return Json(new { success = false, message = "Zaten kapatılmış." });
      ticket.Status = true;
      ticket.Description = dto.Note;
      await _DbContext.SaveChangesAsync();
      if (!string.IsNullOrWhiteSpace(ticket.EMail))
      {
        var mailDto = new EmailRequestDto
        {
          To = ticket.EMail,
          Subject = $"Talebiniz Kapatıldı - {ticket.Subject}",
          Body = $@" <p>Merhaba {ticket.NameSurname},</p>
                <p>Destek talebiniz kapatılmıştır. Cevap:</p>
                <blockquote>{dto.Note}</blockquote>
                <br/>İyi günler."
        };
        await _EmailService.SendAsync(mailDto);
      }
      return Json(new { success = true, message = "Ticket başarıyla kapatıldı ve kullanıcıya e-posta gönderildi." });
    }

  }
}
