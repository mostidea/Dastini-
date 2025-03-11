namespace Shift_System.Domain.Entities.Models
{
  public class UpdateResourceDto
  {
    public string Key { get; set; }
    public Dictionary<string, string> Values { get; set; }
  }
}
