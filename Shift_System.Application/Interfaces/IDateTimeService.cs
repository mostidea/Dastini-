namespace Shift_System.Application.Interfaces
{
    public interface IDateTimeService
    {
        DateTime DateTime { get; }
    }

    public class DateTimeService : IDateTimeService
    {
        public DateTime DateTime => DateTime.Now;
    }
}