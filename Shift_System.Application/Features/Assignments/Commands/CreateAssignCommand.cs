using MediatR;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Features.Assignments.Events;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Assignments.Commands
{
    public record CreateAssignCommand : IRequest<Result<Guid>>, IMapFrom<AssignList>
    {
        public Guid? ShiftId { get; set; }
        public Guid? TeamId { get; set; }
    }

    internal class CreateAssignCommandHandler : IRequestHandler<CreateAssignCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISmsService _SmsService;

        public CreateAssignCommandHandler(IUnitOfWork unitOfWork, ISmsService smsService)
        {
            _unitOfWork = unitOfWork;
            _SmsService = smsService;
        }
        public async Task<Result<Guid>> Handle(CreateAssignCommand command, CancellationToken cancellationToken)
        {
            var _assign = new AssignList()
            {
                ShiftId = command.ShiftId,
                TeamId = command.TeamId,
                CreatedDate = DateTime.Now,
            };
            await _unitOfWork.Repository<AssignList>().AddAsync(_assign);
            _assign.AddDomainEvent(new AssignCreatedEvent(_assign));
            await _unitOfWork.Save(cancellationToken);

            var _Smsmodel = new SmsSendModel()
            {
                PhoneNumber = "5344608091",
                Message = "DASFSDLŞFJDSGKDFJHDFKDJFDK",
            };
            await _SmsService.SendSmsAsync(_Smsmodel);
            return await Result<Guid>.SuccessAsync(_assign.Id, Messages.Added_Success_TR);
        }
    }
}
