using Microsoft.AspNetCore.Identity;

namespace Shift_System.Domain.Entities.Tables
{
  public class AppUser : IdentityUser
  {

    public int? TCNo { get; set; }
    public int? TaxNumber { get; set; }
    public int? OTPCode { get; set; }


    public string? FullName { get; set; }
    // BaseAuditableEntity özellikleri
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public bool? IsDeleted { get; set; }
    //public bool Status { get; set; }
    public string? Picture { get; set; }
    public bool? FirstLogin { get; set; }
    public ICollection<Store> Stores { get; set; } = new List<Store>();
    // Relationship: One user can have many payment histories and orders
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<UserLog> UserLogs { get; set; } = new List<UserLog>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<TicketAnswer> TicketAnswers { get; set; } = new List<TicketAnswer>();
    public ICollection<Favourite> Favourites { get; set; } = new List<Favourite>();
    public ICollection<OrderMarket> OrdersMarkets { get; set; } = new List<OrderMarket>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    // User-Coupon ilişkilendirme
    public ICollection<Coupon> Coupons { get; set; } = new List<Coupon>();
    public ICollection<TicketMarket> TicketMarkets { get; set; } = new List<TicketMarket>();

  }
}
