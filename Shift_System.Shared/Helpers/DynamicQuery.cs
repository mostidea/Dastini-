namespace Shift_System.Shared.Helpers
{
    public class DynamicQuery
    {
        public FilterGroup? Filter { get; set; } // AND/OR destekli grup
        public List<Sort> Sort { get; set; } = new();
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }

    public class FilterGroup
    {
        public string Logic { get; set; } = "and"; // "and" veya "or"
        public List<Filter> Filters { get; set; } = new(); // Düz liste
    }

    public class Filter
    {
        public string Field { get; set; } = string.Empty;
        public string Operator { get; set; } = "eq"; // eq, contains, gt, lt vb.
        public object? Value { get; set; }
    }

    public class Sort
    {
        public string Field { get; set; } = string.Empty;
        public string Dir { get; set; } = "asc"; // asc veya desc
    }
}
