using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Domain.Entities.Models
{
  public class UserViewModel
  {
    public AppUser User { get; set; }
    public List<string> Roles { get; set; }
  }
  public class UserAccountInfoDto
  {
    public bool EmailConfirmed { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTime? CreatedDate { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<UserLogItemDto> Logs { get; set; } = new();
  }
  public class UserLogItemDto
  {
    public Guid Id { get; set; }
    public string OperationTypeName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
  }
  public class NotificationListItemDto
  {
    public Guid Id { get; set; }
    public string OperationTypeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool Status { get; set; }
    public Guid? OperationTypeId { get; set; }
    public Guid? DataId { get; set; }
  }
}
