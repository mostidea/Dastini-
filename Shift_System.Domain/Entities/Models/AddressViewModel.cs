using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Domain.Entities.Models
{
  public class AddressViewModel
  {
    public List<Favourite> Favourites { get; set; }
    public List<Coupon> Coupons { get; set; }
    public List<Address> Addresses { get; set; }
    public List<City> Cities { get; set; }
    public List<OrderMarket> MarketOrders { get; set; }
    public AppUser LoggedInUser { get; set; } // Login olan kullanıcıyı buraya ekledik
  }
}
