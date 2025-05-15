using System.ComponentModel.DataAnnotations;

namespace Shift_System.Domain.Entities.Models
{
  public record VerifyLoginModel
  {
    public VerifyLoginModel(string phone,  string code)
    {
      Phone = phone;
      Code = code;
    }

    [Required(ErrorMessage = "Phone is required")]
    public string? Phone { get; set; }

    public string? Code { get; set; }
  }
}
