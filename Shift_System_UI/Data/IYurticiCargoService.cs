using ServiceReference1;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System_UI.Data
{
  public interface IYurticiCargoService
  {
    Task<(bool Success, string Message)> CancelShipmentAsync(OrderMarket order);
    Task<(bool Success, string Message, string? CargoKey, string? InvoiceKey, string? JobId)> CreateShipmentAsync(OrderMarket order);
    Task<(bool Success, string Message, object? Data)> QueryShipmentAsync(OrderMarket order);
  }

  public class YurticiCargoService : IYurticiCargoService
  {
    private readonly IUnitOfWork _unitOfWork;

    public YurticiCargoService(IUnitOfWork unitOfWork)
    {
      _unitOfWork = unitOfWork;
    }

    public async Task<(bool Success, string Message)> CancelShipmentAsync(OrderMarket order)
    {
      var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);
      var request = new cancelShipment
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0bB49G97K",
        userLanguage = "TR",
        cargoKeys = new[] { order.YurticiCargoKey }
      };

      var response = await client.cancelShipmentAsync(request);
      var result = response.cancelShipmentResponse.ShippingOrderResultVO;

      if (result.outFlag == "0" &&
          result.outResult == "Başarılı" &&
          result.shippingCancelDetailVO != null &&
          result.shippingCancelDetailVO.Any(x => x.operationStatus == "CNL"))
      {
        order.Shipped = false;
        order.YurticiJobId = null;
        order.YurticiCargoKey = null;
        order.YurticiInvoiceKey = null;
        order.CargoCompany = null;
        order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId);

        await _unitOfWork.Save(new CancellationToken());
        return (true, "Gönderi başarıyla iptal edildi.");
      }

      return (false, "İptal başarısız: " + result.outResult);
    }

    public async Task<(bool Success, string Message, string? CargoKey, string? InvoiceKey, string? JobId)> CreateShipmentAsync(OrderMarket order)
    {
      var cargoKey = $"ORD-{order.OrderNumber}-{DateTime.Now:yyyyMMddHHmmss}";
      var invoiceKey = $"INV-{order.OrderNumber}-{DateTime.Now:yyyyMMddHHmmss}";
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
                      cargoKey = cargoKey,
    invoiceKey = invoiceKey,
    receiverCustName = order.AddressId != null ? order.Address!.AppUser?.FullName ?? order.FullName : order.FullName,
    receiverAddress = order.AddressId != null ? order.Address!.AddressLine1 : order.AddressLine1,
    cityName = order.AddressId != null ? order.Address!.City?.Name : order.City?.Name,
    townName = order.AddressId != null ? order.Address!.District?.Name : order.District?.Name,
    receiverPhone1 = order.AddressId != null ? order.Address!.AppUser?.PhoneNumber ?? order.PhoneNumber : order.PhoneNumber,
    emailAddress = order.AddressId != null ? order.Address!.AppUser?.Email ?? order.Email : order.Email,
    cargoCount = 1,
    desi = 1,
    desiSpecified = true,
    kg = 1,
    kgSpecified = true,
    specialField1 = "1$123456#",
    orgReceiverCustId = "123456"
                    }                }
      };

      var response = await client.createShipmentAsync(request);
      var result = response.createShipmentResponse.ShippingOrderResultVO;

      if (result.outFlag == "0" && result.outResult == "Başarılı")
      {
        order.Shipped = true;
        order.CargoCompany = 2;
        order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderPrepearingOperationTypeId);
        order.YurticiCargoKey = result.shippingOrderDetailVO.Select(x => x.cargoKey).FirstOrDefault();
        order.YurticiInvoiceKey = result.shippingOrderDetailVO.Select(x => x.invoiceKey).FirstOrDefault();
        order.YurticiJobId = result.jobId.ToString();

        await _unitOfWork.Save(new CancellationToken());
        return (true, "Yurtiçi gönderi başarıyla oluşturuldu.", order.YurticiCargoKey, order.YurticiInvoiceKey, order.YurticiJobId);
      }

      return (false, $"Gönderi oluşturulamadı: {result.outResult}", null, null, null);
    }

    public async Task<(bool Success, string Message, object? Data)> QueryShipmentAsync(OrderMarket order)
    {
      var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);
      var request = new queryShipment
      {
        wsUserName = "4452G1183115706",
        wsPassword = "ZGY54pi0bB49G97K",
        wsLanguage = "TR",
        keys = new[] { order.YurticiCargoKey },
        keyType = 0,
        addHistoricalData = true,
        onlyTracking = false
      };

      var response = await client.queryShipmentAsync(request);
      var detail = response.queryShipmentResponse.ShippingDeliveryVO.shippingDeliveryDetailVO?.FirstOrDefault();

      if (detail == null)
        return (false, "Kargo sorgu detayı bulunamadı.", null);

      return (true, "Başarılı", new
      {
        CargoKey = detail.cargoKey,
        InvoiceKey = detail.invoiceKey,
        OperationMessage = detail.operationMessage,
        OperationStatus = detail.operationStatus,
        JobId = detail.jobId,
        ItemDetails = detail.shippingDeliveryItemDetailVO
      });
    }
  }
}
