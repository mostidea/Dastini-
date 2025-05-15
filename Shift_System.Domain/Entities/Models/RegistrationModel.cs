using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Shift_System.Domain.Entities.Models
{
  public class RegistrationModel
  {

    //public string? Username { get; set; }


    [Required(ErrorMessage = "Name is required")]
    public string? Name { get; set; }
    [Required(ErrorMessage = "Surname is required")]
    public string? Surname { get; set; }
    [EmailAddress]
    [Required(ErrorMessage = "Email is required")]
    public string? Email { get; set; }
    [Required(ErrorMessage = "Password is required")]
    public string? Password { get; set; }
    [Required(ErrorMessage = "Password is required")]
    public string? ConfirmPassword { get; set; }
    [Required(ErrorMessage = "Email is required")]
    public string? PhoneNumber { get; set; }
  }
}
