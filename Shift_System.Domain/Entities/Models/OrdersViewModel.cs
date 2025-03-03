using Shift_System.Domain.Entities.Tables;

namespace Shift_System.Domain.Entities.Models
{
    public class OrdersViewModel
    {
        public List<Order> Orders { get; set; }
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
        public string DateFilter { get; set; }
        public string SearchQuery { get; set; }
    }

}
