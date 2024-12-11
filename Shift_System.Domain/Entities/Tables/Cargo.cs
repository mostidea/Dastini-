using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Cargo : BaseAuditableEntity
    {
        public string? Name { get; set; } // Kargo firması adı (örneğin, DHL, UPS)
        public string? Code { get; set; } // Kargo firmasının kodu (örneğin, "DHL", "UPS")
        public string? ApiBaseUrl { get; set; } // Kargo firmasının API temel URL'si
        public string? ApiKey { get; set; } // API anahtarı (kimlik doğrulama için gerekli)
        public string? ApiSecret { get; set; } // API gizli anahtarı (kimlik doğrulama için gerekli)


        // OrderDetails ile ilişki
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
