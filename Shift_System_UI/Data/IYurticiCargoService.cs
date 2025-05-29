using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.EntityFrameworkCore;
using ServiceReference1;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Repositories;

namespace Shift_System_UI.Data
{
  public class ServiceResult<T>
  {
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }

    public static ServiceResult<T> Ok(T data) => new() { Success = true, Data = data };
    public static ServiceResult<T> Fail(string message) => new() { Success = false, Message = message };
  }

  public interface IYurticiCargoService
  {
    Task<ServiceResult<string>> CreateShipmentAsync();
    Task<ServiceResult<string>> CancelShipmentAsync(string cargoKey);
    Task<ServiceResult<string>> QueryShipmentAsync(string cargoKey);

  }

  public class YurticiCargoService : IYurticiCargoService
  {

    private readonly IUnitOfWork _UnitOfWork;

    public YurticiCargoService(IUnitOfWork unitOfWork)
    {
      _UnitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<string>> CreateShipmentAsync()
    {
      try
      {
        //var order = await _UnitOfWork.Repository<OrderMarket>().Entities.Include(x => x.OrderDetailMarkets).Include(x => x.AppUser).FirstOrDefaultAsync(x => x.Id == orderId);

        var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        var request = new createShipment
        {
          wsUserName = "4452G1183115706",
          wsPassword = "ZGY54pi0bB49G97K",
          userLanguage = "TR",
          ShippingOrderVO = new[]
            {
                    new ShippingOrderVO
                    {
                        cargoKey = "CARGO12345",
                        invoiceKey = "INV12345",
                        receiverCustName = "EMRAH ABAY",
                        receiverAddress = "Maslak Mah. Büyükdere Cad. No:1",
                        cityName = "İstanbul",
                        townName = "Sarıyer",
                        receiverPhone1 = "2121234567",
                        cargoCount = 1,
                        desi = 1,
                        desiSpecified = true,
                        kg = 1,
                        kgSpecified = true,
                        specialField1 = "1$123456#",
                        orgReceiverCustId = "123456",
                        emailAddress = "emrah@example.com"
                    }
                }
        };

        var response = await client.createShipmentAsync(request);

        var result = response.createShipmentResponse.ShippingOrderResultVO;

        var detail = result.shippingOrderDetailVO.FirstOrDefault();
        var message = $"Durum: {result.outResult} | JobId: {result.jobId}";

        if (detail != null)
        {
          message += $" | CargoKey: {detail.cargoKey} | Fatura: {detail.invoiceKey} | Hata: {detail.errMessage}";
        }

        //order.DHLBarcoded = true;
        //  order.DHLShipmentId = result?.FirstOrDefault()?.shipmentId;
        //  await _unitOfWork.Save(new CancellationToken());

        return ServiceResult<string>.Ok(message);

      }
      catch (Exception ex)
      {
        return ServiceResult<string>.Fail("Hata" + ex.Message);

      }
    }

    public async Task<ServiceResult<string>> CancelShipmentAsync(string cargoKey)
    {
      try
      {
        var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        var request = new cancelShipment
        {
          wsUserName = "4452G1183115706",
          wsPassword = "ZGY54pi0bB49G97K",
          userLanguage = "TR",
          cargoKeys = new[] { cargoKey }
        };

        var response = await client.cancelShipmentAsync(request);
        var result = response.cancelShipmentResponse.ShippingOrderResultVO;

        if (result.outFlag == "0")
          return ServiceResult<string>.Fail($"İptal Hatası: {result.outResult}");

        var detail = result.shippingCancelDetailVO?.FirstOrDefault();

        string message = $"İptal Başarılı. Durum: {result.outResult}";
        if (detail != null)
        {
          message += $" | CargoKey: {detail.cargoKey} | DocId: {detail.docId} | Fatura: {detail.invoiceKey}";
        }

        return ServiceResult<string>.Ok(message);
      }
      catch (Exception ex)
      {
        return ServiceResult<string>.Fail($"Hata: {ex.Message}");
      }
    }

    public async Task<ServiceResult<string>> QueryShipmentAsync(string cargoKey)
    {
      try
      {
        var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        var request = new queryShipment
        {
          wsUserName = "4452G1183115706",
          wsPassword = "ZGY54pi0bB49G97K",
          wsLanguage = "TR",
          keys = new[] { cargoKey },
          keyType = 0,
          addHistoricalData = true,
          onlyTracking = false
        };

        var response = await client.queryShipmentAsync(request);
        var result = response.queryShipmentResponse.ShippingDeliveryVO;

        if (result.outFlag == "0")
          return ServiceResult<string>.Fail($"Sorgulama Hatası: {result.outResult}");

        return ServiceResult<string>.Ok($"Takip bilgisi: {result.shippingDeliveryDetailVO?[0]?.operationMessage ?? "Veri yok"}");
      }
      catch (Exception ex)
      {
        return ServiceResult<string>.Fail($"Hata: {ex.Message}");
      }
    }

  }
}
