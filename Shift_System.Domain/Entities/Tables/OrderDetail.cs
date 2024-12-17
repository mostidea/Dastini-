using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class OrderDetail : BaseAuditableEntity
    {
        //public string? CargoTrackingNo { get; set; } // Kargo takip numarası (API ile sorgulanacak)
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //public Guid? CarrierId { get; set; } // Kargo firması ID'si
        //public Cargo? Cargo { get; set; } // Kargo firması ile ilişki
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public Guid? OrderId { get; set; }
        public Order? Order { get; set; }
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public Guid? ProductId { get; set; }
        public Product? Product { get; set; }
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }

        // Warehouse ile ilişki
        public Guid? WarehouseId { get; set; } // Nullable Foreign Key
        public Warehouse? Warehouse { get; set; } // Navigation Property

        // İşlem Tipi ile ilişki
        public Guid? OperationTypeId { get; set; } // Nullable Foreign Key
        public OperationType? OperationType { get; set; } // Navigation Property

    }
}


