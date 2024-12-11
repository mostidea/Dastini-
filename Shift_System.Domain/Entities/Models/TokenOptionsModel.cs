namespace Shift_System.Domain.Entities.Models
{
    public class TokenOptionsModel
    {
        public string? BaseApiUrl { get; set; }
        public string? Audience { get; set; }
        public string? Issuer { get; set; }
        public int AccessTokenExpiration { get; set; }
        public string? SecurityKey { get; set; }
    }
}