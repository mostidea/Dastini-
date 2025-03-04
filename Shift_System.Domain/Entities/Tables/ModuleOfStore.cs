using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class ModuleOfStore : BaseAuditableEntity
    {

        public Guid? LicenceKey { get; set; }

        public Guid? ModulePackageId { get; set; }
        public ModulePackage? ModulePackage { get; set; }


        public Guid StoreId { get; set; }
        public Store Store { get; set; }


        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public Guid? OperationTypeId { get; set; }
        public OperationType? OperationType { get; set; }

    }
}
