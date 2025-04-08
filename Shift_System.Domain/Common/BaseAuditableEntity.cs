using Shift_System.Domain.Common.Interfaces;

namespace Shift_System.Domain.Common
{
  public abstract class BaseAuditableEntity : BaseEntity, IAuditableEntity
  {
    public string? Slug { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
    public bool? Status { get; set; }
    public bool? IsDeleted { get; set; }
    public string? Description { get; set; }
    public string? Name { get; set; }

  }
}
