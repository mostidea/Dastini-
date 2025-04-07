namespace Shift_System.Domain.Entities.Models
{
 public class AddOrderRequestDto
 {
  public Guid? AddressId { get; set; }
  public Guid? CityId { get; set; }
  public Guid? DistrictId { get; set; }
  public Guid? NeighbourhoodId { get; set; }
  public string? AddressLine1 { get; set; }
  public string? PostalCode { get; set; }
  public string? FullName { get; set; }
  public string? Email { get; set; }
  public string? Phone { get; set; }
 }
}
