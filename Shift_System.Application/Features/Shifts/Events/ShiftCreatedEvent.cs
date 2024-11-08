using Shift_System.Domain.Common;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Application.Features.Shifts.Events
{
    public class ShiftCreatedEvent : BaseEvent
    {
        public ShiftList ShiftList { get; }

        public ShiftCreatedEvent(ShiftList shift)
        {
            ShiftList = shift;
        }

    }
}