using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class MainCategory : BaseAuditableEntity
  {
    public ICollection<Category> Categories { get; set; } = new List<Category>();
  }
}
