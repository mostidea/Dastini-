using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class OrderMarket : BaseAuditableEntity
  {
    public bool? Invoiced { get; set; }



    public bool? Shipped { get; set; }


    public int? CargoCompany { get; set; }
    public string? TrackingNumber { get; set; }
    //public string? MngBarcode { get; set; } // örn: SIPARIS34567_PARCA1


    public string? MNGZplContentJson { get; set; } // JSON string olarak barcodlar



    //for MNG
    public bool? MNGBarcoded { get; set; }
    public string? MNGReferenceId { get; set; }
    public string? MNGOrderInvoiceId { get; set; }
    public string? MNGShipperBranchCode { get; set; }
    //for MNG


    public double? Latitude { get; set; }
    public double? Longitude { get; set; }


    public bool? IsRejected { get; set; }
    public string? RejectedAnswer { get; set; }


    public decimal TotalPrice { get; set; }
    public string? OrderNumber { get; set; }


    public string? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }


    public Guid? AddressId { get; set; }
    public Address? Address { get; set; }


    /// Eğer login değilse bu bilgiler tutulacak.
    public Guid? CityId { get; set; }
    public City? City { get; set; }


    public Guid? DistrictId { get; set; }
    public District? District { get; set; }


    public Guid? NeighbourhoodId { get; set; }
    public Neighbourhood? Neighbourhood { get; set; }


    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? AddressLine1 { get; set; }
    public string? PostalCode { get; set; }

    /// Eğer login değilse bu bilgiler tutulacak.
    public int? TCNo { get; set; }
    public int? TaxNumber { get; set; }



    public Guid? StoreId { get; set; }
    public Store? Store { get; set; }

    // Kupon ilişkisi (Bir sipariş sadece bir kupon kullanabilir)
    public Guid? CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public Guid? OperationTypeId { get; set; }
    public OperationType? OperationType { get; set; }

    public ICollection<OrderDetailMarket> OrderDetailMarkets { get; set; } = new List<OrderDetailMarket>();
  }
}
