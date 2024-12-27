using System.ComponentModel.DataAnnotations;

namespace Shift_System.Domain.Entities.Models
{
    public record LoginModel
    {
        public LoginModel(string username, string password, string code)
        {
            Username = username;
            Password = password;
            Code = code;
        }
        [Required(ErrorMessage = "User Name is required")]
        public string? Username { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
        public string? Code { get; set; }
    }
}