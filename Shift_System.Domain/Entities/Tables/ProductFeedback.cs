using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class ProductFeedback : BaseAuditableEntity
  {
    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }

    public int? Rating { get; set; }            // 1-5 arası isteğe bağlı puan

  }
}
