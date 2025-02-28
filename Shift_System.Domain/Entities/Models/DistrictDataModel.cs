namespace Shift_System.Domain.Entities.Models
{
    public class DistrictDataModel
    {
        public string Name { get; set; }
        public List<QuarterDataModel> Quarters { get; set; } = new();
    }
}
