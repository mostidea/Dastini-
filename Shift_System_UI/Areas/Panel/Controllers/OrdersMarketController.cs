using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceReference1;
using Shift_System.Application.Interfaces;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using Shift_System_UI.Data;

namespace Shift_System_UI.Areas.Panel.Controllers
{
    [Area("Panel")]
    [Authorize(Roles = "SuperAdmin,Dealer")]
    public class OrdersMarketController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IOrderServiceMarket _OrderServiceMarket;
        private readonly IDHLCargoService _DHLCargoService;

        public OrdersMarketController(IUnitOfWork unitOfWork, IOrderServiceMarket orderServiceMarket, IDHLCargoService dHLCargoService)
        {
            _UnitOfWork = unitOfWork;
            _OrderServiceMarket = orderServiceMarket;
            _DHLCargoService = dHLCargoService;
        }

        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            var orderDetails = await _OrderServiceMarket.GetOrderDetailsByIdAsync(id);
            var orderMarket = orderDetails.First().OrderMarket;
            if (!User.IsInRole("SuperAdmin"))
            {
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var isOwner = await _UnitOfWork.Repository<Store>().Entities.AnyAsync(x => x.Id == orderMarket.StoreId && x.UserId == currentUserId);
                if (!isOwner)
                    return Forbid();
            }
            ViewBag.Stores = await _UnitOfWork.Repository<Store>().Entities.Include(x => x.AppUser).Include(x => x.City).Include(x => x.District).ToListAsync();
            var storeStockList = orderMarket.StoreId.HasValue ? await _UnitOfWork.Repository<ProductStockOfStore>().Entities.Where(x => x.StoreId == orderMarket.StoreId).ToListAsync() : new List<ProductStockOfStore>();
            var productVariantStockList = User.IsInRole("SuperAdmin") ? await _UnitOfWork.Repository<ProductVariant>().Entities.Where(x => orderDetails.Select(d => d.ProductVariantId).Distinct().Contains(x.Id)).ToListAsync() : new List<ProductVariant>();
            ViewBag.StoreStockList = storeStockList;
            ViewBag.MainStockList = User.IsInRole("SuperAdmin") ? productVariantStockList : null;
            return View(orderDetails);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AssignStoreToOrderMarket([FromBody] AssignStoreModel model)
        {
            var orderMarket = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == model.OrderMarketId);
            orderMarket.StoreId = model.StoreId;
            await _UnitOfWork.Save(new CancellationToken());
            return Ok(new { success = true, message = "Sipariş mağazaya başarıyla atandı." });
        }

        private async Task<bool> IsOrderAccessibleByUser(Guid orderId)
        {
            if (User.IsInRole("SuperAdmin"))
                return true;
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var store = await _UnitOfWork.Repository<Store>().Entities.FirstOrDefaultAsync(s => s.UserId == userId);
            var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderId && x.StoreId == store.Id);
            return order != null;
        }

        //DHL KARGO
        [HttpPost]
        public async Task<IActionResult> CreateDHLBarcode([FromBody] Guid orderId)
        {
            if (!await IsOrderAccessibleByUser(orderId))
                return Forbid();

            var result = await _DHLCargoService.CreateDHLOrderAsync(orderId);
            if (result == null)
            {
                return Ok(new { success = false, message = "Sipariş oluşturulamadı veya zaten kargoya verildi." });
            }

            var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderId);
            if (order != null)
            {
                order.Shipped = true;
                order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderPrepearingOperationTypeId);
                order.CargoCompany = 1;
                order.DHLReferenceId = result.referenceId;
                order.DHLOrderInvoiceId = result.orderInvoiceId;
                order.DHLShipperBranchCode = result.shipperBranchCode;
                await _UnitOfWork.Save(new CancellationToken());
            }
            return Ok(new { success = true, referenceId = result.referenceId, invoiceId = result.orderInvoiceId, branch = result.shipperBranchCode });
        }

        [HttpGet]
        public async Task<IActionResult> GetDHLBarcodes(Guid orderId)
        {
            if (!await IsOrderAccessibleByUser(orderId))
                return Forbid();

            var result = await _DHLCargoService.CreateDHLBarcodeZplAsync(orderId);
            if (result == null || !result.Any())
                return BadRequest("Etiket alınamadı");

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> TrackDHLShipment(string referenceId)
        {
            var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.DHLReferenceId == referenceId);
            if (order == null || !await IsOrderAccessibleByUser(order.Id))
                return Forbid();

            var result = await _DHLCargoService.TrackDHLShipmentAsync(referenceId);
            if (string.IsNullOrEmpty(result))
                return BadRequest("Takip isteği başarısız.");

            return Content(result, "application/json");
        }

        [HttpPost]
        public async Task<IActionResult> CancelDHLShipment([FromBody] Guid orderId)
        {
            if (!await IsOrderAccessibleByUser(orderId))
                return Forbid();

            var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderId);
            if (order == null || string.IsNullOrEmpty(order.DHLReferenceId))
                return BadRequest("Geçerli bir sipariş bulunamadı.");

            var result = await _DHLCargoService.CancelDHLOrderAsync(order.DHLReferenceId);
            if (!result)
                return BadRequest("İptal işlemi başarısız oldu.");

            order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId);
            order.Shipped = false;
            order.DHLBarcoded = false;
            order.DHLReferenceId = null;
            order.DHLZplContentJson = null;
            order.DHLOrderInvoiceId = null;
            order.DHLShipperBranchCode = null;
            await _UnitOfWork.Save(new CancellationToken());
            return Ok(new { success = true, message = "Kargo gönderimi başarıyla iptal edildi." });
        }

        [HttpPost]
        public async Task<IActionResult> CancelDHLBarcode([FromBody] Guid orderId)
        {
            if (!await IsOrderAccessibleByUser(orderId))
                return Forbid();

            var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderId);
            if (order == null || string.IsNullOrEmpty(order.DHLReferenceId) || string.IsNullOrEmpty(order.DHLShipmentId))
                return BadRequest("Referans ID veya gönderi ID eksik.");

            var success = await _DHLCargoService.CancelDHLBarcodeAsync(order.DHLReferenceId, order.DHLShipmentId);
            if (!success) return BadRequest("Barkod iptal edilemedi.");

            order.DHLBarcoded = false;
            order.DHLZplContentJson = null;
            order.TrackingNumber = null;
            order.DHLShipmentId = null;
            await _UnitOfWork.Save(new CancellationToken());

            return Ok(new { success = true, message = "Barkod başarıyla iptal edildi." });
        }
        //DHL KARGO






        //YURTİÇİ KARGO
        [HttpPost]
        public async Task<IActionResult> YurticiCancelShipmentRaw(Guid orderid)
        {
            if (!await IsOrderAccessibleByUser(orderid))
                return Forbid();

            try
            {
                var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderid);
                if (order == null || string.IsNullOrEmpty(order.YurticiCargoKey))
                {
                    return Json(new { success = false, message = "Sipariş ya da CargoKey bulunamadı." });
                }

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
                    await _UnitOfWork.Save(new CancellationToken());

                    return Json(new { success = true, message = "Gönderi başarıyla iptal edildi." });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        message = "İptal başarısız: " + result.outResult
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> YurticiCreateShipmentRaw(Guid orderid)
        {
            if (!await IsOrderAccessibleByUser(orderid))
                return Forbid();

            try
            {
                var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderid);
                if (order == null)
                {
                    return Json(new { success = false, message = "Sipariş Bulunamadı" });
                }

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
                    cargoKey = "TESTCARGO20250529",
                    invoiceKey = "TESTINV20250529",
                    receiverCustName = "TEST MÜŞTERİ",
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

                if (result.outFlag == "0" && result.outResult == "Başarılı")
                {
                    order.Shipped = true;
                    order.CargoCompany = 2;
                    order.OperationTypeId = Guid.Parse(StaticValueHelpers.OrderPrepearingOperationTypeId);
                    order.YurticiCargoKey = result.shippingOrderDetailVO.Select(x => x.cargoKey).FirstOrDefault();
                    order.YurticiInvoiceKey = result.shippingOrderDetailVO.Select(x => x.invoiceKey).FirstOrDefault();
                    order.YurticiJobId = result.jobId.ToString();
                    await _UnitOfWork.Save(new CancellationToken());

                    return Json(new { success = true, message = "Yurtiçi gönderi başarıyla oluşturuldu." });
                }
                else
                {
                    return Json(new { success = false, message = $"Gönderi oluşturulamadı: {result.outResult}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.ToString() });
            }
        }

        [HttpPost]
        public async Task<IActionResult> YurticiQueryShipmentRaw(Guid orderid)
        {
            if (!await IsOrderAccessibleByUser(orderid))
                return Forbid();

            try
            {
                var order = await _UnitOfWork.Repository<OrderMarket>().GetByIdAsync(orderid);
                if (order == null || string.IsNullOrEmpty(order.YurticiCargoKey))
                    return Json(new { success = false, message = "Sipariş veya CargoKey bulunamadı." });

                var client = new ShippingOrderDispatcherServicesClient(
                    ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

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
                    return Json(new { success = false, message = "Kargo sorgu detayı bulunamadı." });

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        CargoKey = detail.cargoKey,
                        InvoiceKey = detail.invoiceKey,
                        OperationMessage = detail.operationMessage,
                        OperationStatus = detail.operationStatus,
                        JobId = detail.jobId,
                        ItemDetails = detail.shippingDeliveryItemDetailVO
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        //YURTİÇİ KARGO





        //[HttpPost]
        //public async Task<IActionResult> YurticiCreateShipmentRaw()
        //{
        //  try
        //  {
        //    var client = new ShippingOrderDispatcherServicesClient(ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        //    var request = new createShipment
        //    {
        //      wsUserName = "4452G1183115706",
        //      wsPassword = "ZGY54pi0bB49G97K",
        //      userLanguage = "TR",
        //      ShippingOrderVO = new[]
        //        {
        //            new ShippingOrderVO
        //            {
        //                cargoKey = "TESTCARGO20250529",
        //                invoiceKey = "TESTINV20250529",
        //                receiverCustName = "TEST MÜŞTERİ",
        //                receiverAddress = "Maslak Mah. Büyükdere Cad. No:1",
        //                cityName = "İstanbul",
        //                townName = "Sarıyer",
        //                receiverPhone1 = "2121234567",
        //                cargoCount = 1,
        //                desi = 1,
        //                desiSpecified = true,
        //                kg = 1,
        //                kgSpecified = true,
        //                specialField1 = "1$123456#",
        //                orgReceiverCustId = "123456",
        //                emailAddress = "emrah@example.com"
        //            }
        //        }
        //    };

        //    var response = await client.createShipmentAsync(request);
        //    return Json(new
        //    {
        //      result = response?.createShipmentResponse,
        //      raw = response
        //    });

        //  }
        //  catch (Exception ex)
        //  {
        //    return Json(new { error = true, message = ex.ToString() });
        //  }
        //}
        //// OrdersMarketController.cs
        //[HttpPost]
        //public async Task<IActionResult> YurticiCancelShipmentRaw()
        //{
        //  try
        //  {
        //    var client = new ShippingOrderDispatcherServicesClient(
        //        ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        //    var request = new cancelShipment
        //    {
        //      wsUserName = "4452G1183115706",
        //      wsPassword = "ZGY54pi0bB49G97K",
        //      userLanguage = "TR",
        //      cargoKeys = new[] { "TESTCARGO20250529" } // Aynı cargoKey ile deniyorsak burası güncel olmalı
        //    };

        //    var response = await client.cancelShipmentAsync(request);
        //    return Json(new
        //    {
        //      result = response?.cancelShipmentResponse,
        //      raw = response
        //    });
        //  }
        //  catch (Exception ex)
        //  {
        //    return Json(new { error = true, message = ex.ToString() });
        //  }
        //}

        //[HttpPost]
        //public async Task<IActionResult> YurticiQueryShipmentRaw()
        //{
        //  try
        //  {
        //    var client = new ShippingOrderDispatcherServicesClient(
        //        ShippingOrderDispatcherServicesClient.EndpointConfiguration.ShippingOrderDispatcherServicesPort);

        //    var request = new queryShipment
        //    {
        //      wsUserName = "4452G1183115706",
        //      wsPassword = "ZGY54pi0bB49G97K",
        //      wsLanguage = "TR",
        //      keys = new[] { "TESTCARGO20250529" },
        //      keyType = 0, // 0: cargoKey
        //      addHistoricalData = true,
        //      onlyTracking = false
        //    };

        //    var response = await client.queryShipmentAsync(request);
        //    return Json(new
        //    {
        //      result = response?.queryShipmentResponse,
        //      raw = response
        //    });
        //  }
        //  catch (Exception ex)
        //  {
        //    return Json(new { error = true, message = ex.ToString() });
        //  }
        //}

    }
}
