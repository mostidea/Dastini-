namespace Shift_System.Domain.Entities.Models
{
  public class AddTicketMarketDto
  {
    public string NameSurname { get; set; }
    public string EMail { get; set; }
    public string Phone { get; set; }
    public Guid SubjectId { get; set; }
    public string Message { get; set; }
  }
}
