using System.ComponentModel.DataAnnotations;

namespace Shift_System.Domain.Entities.Models
{
  public record LoginModel
  {
    public LoginModel(string phone, string password)
    {
      Phone = phone;
      Password = password;
    }

    [Required(ErrorMessage = "Phone is required")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Password is required")]
    public string? Password { get; set; }

  }
}
