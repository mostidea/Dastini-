using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
  public class Invoice : BaseAuditableEntity
  {

    public string? InvoiceNumber { get; set; }
    public decimal? Amount { get; set; }

    // Alıcı Bilgileri
    public string? ReceiverVKN_TCKN { get; set; }
    public string? ReceiverName { get; set; }
    public string? ReceiverAddress { get; set; }

    // Gönderici Bilgileri
    public string? SenderVKN_TCKN { get; set; }
    public string? SenderName { get; set; }
    public string? SenderAddress { get; set; }


    public string? UUID { get; set; }
    public string? EnvelopeUUID { get; set; }
    public bool IsSent { get; set; }

  }
}
