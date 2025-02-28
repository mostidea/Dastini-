namespace Shift_System.Domain.Entities.Models
{
    public class ProvinceDataModel
    {
        public string Name { get; set; }
        public List<TownDataModel> Towns { get; set; } = new();
    }
}
