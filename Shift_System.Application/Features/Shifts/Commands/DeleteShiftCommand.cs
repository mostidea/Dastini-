using MediatR;
using Shift_System.Application.Common.Mappings;
using Shift_System.Application.Features.Shifts.Events;
using Shift_System.Application.Interfaces.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Features.Shifts.Commands
{
    public record DeleteShiftCommand : IRequest<Result<Guid>>, IMapFrom<ShiftList>
    {
        public Guid Id { get; set; }
        public DeleteShiftCommand()
        {
        }
        public DeleteShiftCommand(Guid id)
        {
            Id = id;
        }
    }
    internal class DeleteShiftCommandHandler : IRequestHandler<DeleteShiftCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteShiftCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<Guid>> Handle(DeleteShiftCommand command, CancellationToken cancellationToken)
        {
            var _shiftList = await _unitOfWork.Repository<ShiftList>().GetByIdAsync(command.Id);
            if (_shiftList != null)
            {
                await _unitOfWork.Repository<ShiftList>().DeleteAsync(_shiftList);
                _shiftList.AddDomainEvent(new ShiftListDeletedEvent(_shiftList));
                await _unitOfWork.Save(cancellationToken);
                return await Result<Guid>.SuccessAsync(_shiftList.Id, Messages.Deleted_Success_TR);
            }
            else
            {
                return await Result<Guid>.FailureAsync(Messages.Data_Not_Found_TR);
            }
        }
    }
}

