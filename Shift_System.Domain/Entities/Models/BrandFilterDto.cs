namespace Shift_System.Domain.Entities.Models
{
  public class BrandFilterDto
  {
    public string SearchQuery { get; set; } = "";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string SortColumn { get; set; } = "Name";
    public string SortOrder { get; set; } = "asc";
  }
}
