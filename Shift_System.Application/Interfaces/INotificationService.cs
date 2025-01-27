using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public class CreateNotificationDto
    {
        public string UserId { get; set; }
        public string Description { get; set; }
        public Guid OperationTypeId { get; set; }
    }
    public interface INotificationService
    {
        Task<Result<Guid>> ConfirmOrder(CreateNotificationDto notificationDto);
    }
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        public NotificationService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _UserManager = userManager;
        }
        public async Task<Result<Guid>> ConfirmOrder(CreateNotificationDto notificationDto)
        {
            var _checkUser = _UserManager.Users.FirstOrDefaultAsync(x => x.Id == notificationDto.UserId);
            var _checkNotification = await _unitOfWork.Repository<OperationType>().Entities.FirstOrDefaultAsync(x => x.Id == notificationDto.OperationTypeId);
            if (_checkNotification == null)
            {
                return await Result<Guid>.FailureAsync(Messages.NotificationNotFound);
            }
            if (_checkUser == null)
            {
                return await Result<Guid>.FailureAsync(Messages.User_Not_Found_TR);
            }
            var dto = new Notification()
            {
                Description = notificationDto.Description,
                AppUserId = Guid.Parse(notificationDto.UserId).ToString(),
                OperationTypeId = notificationDto.OperationTypeId,
            };
            await _unitOfWork.Repository<Notification>().AddAsync(dto);
            await _unitOfWork.Save(new CancellationToken());
            return await Result<Guid>.SuccessAsync(Messages.OrderConfirmed);
        }
    }
}
