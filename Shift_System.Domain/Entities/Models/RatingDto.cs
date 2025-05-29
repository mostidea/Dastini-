namespace Shift_System.Domain.Entities.Models
{
  public class RatingDto
  {
    public Guid ProductId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
  }
}
