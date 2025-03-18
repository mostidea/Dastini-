using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class Coupon : BaseAuditableEntity
  {

    // User ile ilişki
    public string? AppUserId { get; set; } // IdentityUser'ın primary key'i genelde string olur
    public AppUser? AppUser { get; set; } // Navigation Property


    public float Price { get; set; }
    public string Code { get; set; }



    public DateTime? ExpirationDate { get; set; }



    // Bir kupon birden fazla siparişte kullanılabilir
    public ICollection<OrderMarket> OrderMarkets { get; set; } = new List<OrderMarket>();

  }
}
