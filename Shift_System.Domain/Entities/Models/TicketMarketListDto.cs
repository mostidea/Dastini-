namespace Shift_System.Domain.Entities.Models
{
  public class TicketListDto
  {
    public Guid Id { get; set; }
    public string? TicketNumber { get; set; }
    public int? Subject { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool? UserApproved { get; set; }
  }
  public class TicketMarketListDto
  {
    public Guid Id { get; set; }
    public string? Slug { get; set; }
    public string? SubjectName { get; set; }
    public string? UserName { get; set; }
    public string? NameSurname { get; set; }
    public string? EMail { get; set; }
    public string? Phone { get; set; }
    public DateTime? CreatedDate { get; set; }
    public bool Status { get; set; }
    public string? Message { get; set; }
    public string? Description { get; set; }
  }
}
