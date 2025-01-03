using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Banner : BaseAuditableEntity
    {
        public string? ImageUrl { get; set; }
        public string? PageUrl { get; set; }

        public ICollection<Slider> Sliders { get; set; } = new List<Slider>();
    }
}
