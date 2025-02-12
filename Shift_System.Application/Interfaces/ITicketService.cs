using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface ITicketService
    {
        Task<IActionResult> AddTicket(AddTicketDto ticketDto, string userId);
    }

    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly UserManager<AppUser> _UserManager;

        public TicketService(IHubContext<NotificationHub> hubContext, IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _hubContext = hubContext;
            _UnitOfWork = unitOfWork;
            _UserManager = userManager;
        }


        public async Task<IActionResult> AddTicket(AddTicketDto ticketDto, string userId)
        {
            string filePath = null;

            // 📌 Dosya Yolu: Shift_System_UI/wwwroot/uploads/tickets
            string uploadsFolderPath = Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).FullName, "Shift_System_UI", "wwwroot", "Uploads", "Tickets");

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
                UserId = userId,
                OperationTypeId = Guid.Parse(StaticValueHelpers.NewTicketOperationTypeId),
                CreatedDate = DateTime.Now,
                FilePath = filePath,
                UserApproved = false,
                TicketNumber = ticketNumber
            };

            await _UnitOfWork.Repository<Ticket>().AddAsync(newTicket);
            await _UnitOfWork.Save(new CancellationToken());

            var superAdmin = await _UserManager.Users.FirstOrDefaultAsync(u => u.UserName == "superadmin_User");
            if (superAdmin != null)
            {
                var _MessageCompare = ticketNumber + " numaralı ticket oluşturuldu.";
                var _notifiDto = new Notification
                {
                    DataId = newTicket.Id,
                    Description = _MessageCompare,
                    AppUserId = superAdmin.Id,
                    OperationTypeId = Guid.Parse(StaticValueHelpers.NewTicketOperationTypeId),
                };
                await _UnitOfWork.Repository<Notification>().AddAsync(_notifiDto);
                await _UnitOfWork.Save(new CancellationToken());
                await _hubContext.Clients.User(superAdmin.Id).SendAsync("ReceiveNotification", _MessageCompare);
            }

            return new JsonResult(new { success = true, message = Messages.Added_Success_TR });
        }
    }
}

