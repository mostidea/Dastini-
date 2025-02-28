namespace Shift_System.Domain.Entities.Models
{
    public class TownDataModel
    {
        public string Name { get; set; }
        public List<DistrictDataModel> Districts { get; set; } = new();
    }
}
