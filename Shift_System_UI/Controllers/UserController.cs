using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceReference1;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;
using Shift_System_UI.Data;

namespace Shift_System_UI.Controllers
{
  public class UserController : Controller
  {
    private readonly IUnitOfWork _UnitOfWork;
    private readonly UserManager<AppUser> _UserManager;
    private readonly GeoLocationService _GeoLocationService;
    private readonly IDHLCargoService _DHLCargoService;
    private readonly IHttpClientFactory _httpClientFactory;

    public UserController(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, GeoLocationService geoLocationService, IDHLCargoService dHLCargoService, IHttpClientFactory httpClientFactory)
    {
      _UnitOfWork = unitOfWork;
      _UserManager = userManager;
      _GeoLocationService = geoLocationService;
      _DHLCargoService = dHLCargoService;
      _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
      var _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var _addresses = await _UnitOfWork.Repository<Address>().Entities.Include(x => x.City).Include(x => x.District).Include(x => x.Neighbourhood).Where(x => x.AppUserId == _UserId).ToListAsync();
      var _cities = await _UnitOfWork.Repository<City>().Entities.OrderBy(x => x.Name).ToListAsync();

      var _marketOrders = await _UnitOfWork.Repository<OrderMarket>().Entities.Where(x => x.AppUserId == _UserId).Include(x => x.OperationType).Include(x => x.OrderDetailMarkets)
       .ThenInclude(odm => odm.ProductVariant).ThenInclude(pv => pv.Product).ThenInclude(p => p.ProductImages).Include(x => x.OrderDetailMarkets)
       .ThenInclude(odm => odm.ProductVariant).ThenInclude(pv => pv.Product).ThenInclude(p => p.ProductFeedbacks).OrderByDescending(x => x.CreatedDate).ToListAsync();

      var _loggedInUser = await _UserManager.FindByIdAsync(_UserId);
      var _coupons = await _UnitOfWork.Repository<Coupon>().Entities.Where(x => x.AppUserId == _UserId && x.Status != false).ToListAsync();
      var _favourites = _UnitOfWork.Repository<Favourite>().Entities.Where(x => x.UserId == _UserId).Include(x => x.ProductVariant).ThenInclude(pv => pv.Product).ThenInclude(p => p.ProductImages).Count();
      var model = new AddressViewModel
      {
        Favourites = _favourites,
        Coupons = _coupons,
        Addresses = _addresses,
        Cities = _cities,
        MarketOrders = _marketOrders,
        LoggedInUser = _loggedInUser
      };
      return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddAddress([FromBody] AddressDto model)
    {
      if (!ModelState.IsValid)
        return Json(new { success = false, message = "Geçersiz veri! Lütfen tüm alanları doldurun." });
      if (model.CityId == Guid.Empty || model.DistrictId == Guid.Empty || model.NeighbourhoodId == Guid.Empty)
        return Json(new { success = false, message = "Lütfen şehir, ilçe ve mahalle seçiniz." });
      var cityName = await _UnitOfWork.Repository<City>().Entities.Where(c => c.Id == model.CityId).Select(c => c.Name).FirstOrDefaultAsync();
      var districtName = await _UnitOfWork.Repository<District>().Entities.Where(d => d.Id == model.DistrictId).Select(d => d.Name).FirstOrDefaultAsync();
      var neighbourhoodName = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.Id == model.NeighbourhoodId).Select(n => n.Name).FirstOrDefaultAsync();
      if (string.IsNullOrEmpty(cityName) || string.IsNullOrEmpty(districtName) || string.IsNullOrEmpty(neighbourhoodName))
        return Json(new { success = false, message = "Adres bilgileri eksik veya hatalı!" });
      var fullAddress = $"{model.AddressLine1}, {neighbourhoodName}, {districtName}, {cityName}, Türkiye";
      var coordinates = await _GeoLocationService.GetCoordinatesAsync(fullAddress);
      if (coordinates == null)
        return Json(new { success = false, message = "Adres koordinatları bulunamadı. Lütfen geçerli bir adres giriniz." });
      var newAddress = new Address
      {
        Name = model.Name,
        AppUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
        AddressLine1 = model.AddressLine1,
        CityId = model.CityId,
        DistrictId = model.DistrictId,
        NeighbourhoodId = model.NeighbourhoodId,
        PostalCode = model.PostalCode,
        Latitude = coordinates?.Latitude,
        Longitude = coordinates?.Longitude
      };
      await _UnitOfWork.Repository<Address>().AddAsync(newAddress);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = "Adres başarıyla eklendi!" });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAddress([FromBody] AddressDto model)
    {
      if (!ModelState.IsValid)
        return Json(new { success = false, message = "Geçersiz veri!" });
      if (!model.Id.HasValue)
        return Json(new { success = false, message = "Adres ID bulunamadı!" });
      var existingAddress = await _UnitOfWork.Repository<Address>().GetByIdAsync(model.Id.Value);
      if (existingAddress == null)
        return Json(new { success = false, message = "Adres bulunamadı!" });
      bool isLocationChanged = existingAddress.CityId != model.CityId ||
                   existingAddress.DistrictId != model.DistrictId ||
                   existingAddress.NeighbourhoodId != model.NeighbourhoodId ||
                   existingAddress.AddressLine1 != model.AddressLine1;
      string cityName = await _UnitOfWork.Repository<City>().Entities.Where(c => c.Id == model.CityId).Select(c => c.Name).FirstOrDefaultAsync();
      string districtName = await _UnitOfWork.Repository<District>().Entities.Where(d => d.Id == model.DistrictId).Select(d => d.Name).FirstOrDefaultAsync();
      string neighbourhoodName = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.Id == model.NeighbourhoodId).Select(n => n.Name).FirstOrDefaultAsync();
      if (string.IsNullOrEmpty(cityName) || string.IsNullOrEmpty(districtName) || string.IsNullOrEmpty(neighbourhoodName))
        return Json(new { success = false, message = "Adres bilgileri eksik veya hatalı!" });
      if (isLocationChanged)
      {
        var fullAddress = $"{model.AddressLine1}, {neighbourhoodName}, {districtName}, {cityName}, Türkiye";
        var coordinates = await _GeoLocationService.GetCoordinatesAsync(fullAddress);
        if (coordinates == null)
          return Json(new { success = false, message = "Yeni adres için koordinat bulunamadı. Lütfen geçerli bir adres giriniz." });
        existingAddress.Latitude = coordinates?.Latitude;
        existingAddress.Longitude = coordinates?.Longitude;
      }
      existingAddress.AddressLine1 = model.AddressLine1;
      existingAddress.Name = model.Name;
      existingAddress.CityId = model.CityId;
      existingAddress.DistrictId = model.DistrictId;
      existingAddress.NeighbourhoodId = model.NeighbourhoodId;
      existingAddress.PostalCode = model.PostalCode;
      await _UnitOfWork.Repository<Address>().UpdateAsync(existingAddress);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = "Adres başarıyla güncellendi!" });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAddress([FromBody] Guid id)
    {
      var address = await _UnitOfWork.Repository<Address>().GetByIdAsync(id);
      if (address == null)
        return Json(new { success = false, message = Messages.Data_Not_Found_TR });
      await _UnitOfWork.Repository<Address>().DeleteAsync(address);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = Messages.Deleted_Success_TR });
    }

    [HttpGet]
    public async Task<IActionResult> GetDistrictsByCityId(Guid cityId)
    {
      if (cityId == Guid.Empty)
        return Json(new { success = false, message = "Şehir ID geçersiz!" });
      var districts = await _UnitOfWork.Repository<District>().Entities.Where(d => d.CityId == cityId).ToListAsync();
      return Json(districts);
    }

    [HttpGet]
    public async Task<IActionResult> GetNeighbourhoodsByDistrictId(Guid districtId)
    {
      var neighbourhoods = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.DistrictId == districtId).ToListAsync();
      return Json(new { success = true, data = neighbourhoods });
    }

    [HttpGet]
    public async Task<IActionResult> GetById(Guid id)
    {
      var address = await _UnitOfWork.Repository<Address>().Entities.Include(a => a.City).Include(a => a.District).Include(a => a.Neighbourhood).FirstOrDefaultAsync(a => a.Id == id);
      if (address == null)
        return Json(new { success = false, message = "Adres bulunamadı!" });
      return Json(new
      {
        success = true,
        id = address.Id,
        addressLine1 = address.AddressLine1,
        name = address.Name,
        cityId = address.CityId,
        districtId = address.DistrictId,
        neighbourhoodId = address.NeighbourhoodId,
        postalCode = address.PostalCode
      });
    }

    [HttpPost]
    public async Task<IActionResult> SubmitRating([FromBody] RatingDto model)
    {
      if (!ModelState.IsValid || model.ProductId == Guid.Empty || model.Rating < 1 || model.Rating > 5)
        return Json(new { success = false, message = "Geçerli bir puan ve yorum giriniz." });
      var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var _findUser = await _UserManager.FindByIdAsync(userId);
      var hasOrderedProduct = await _UnitOfWork.Repository<OrderDetailMarket>().Entities.Include(od => od.OrderMarket).AnyAsync(od => od.ProductId == model.ProductId && od.OrderMarket.AppUserId == userId);
      if (!hasOrderedProduct)
        return Json(new { success = false, message = "Bu ürünü sipariş etmediğiniz için yorum yapamazsınız." });
      var hasAlreadyCommented = await _UnitOfWork.Repository<ProductFeedback>().Entities.Join(_UnitOfWork.Repository<OrderDetailMarket>().Entities.Include(od => od.OrderMarket),
              feedback => feedback.ProductId, odm => odm.ProductId, (feedback, odm) => new { feedback, odm }).AnyAsync(x => x.feedback.ProductId == model.ProductId && x.odm.OrderMarket.AppUserId == userId);
      if (hasAlreadyCommented)
        return Json(new { success = false, message = "Bu ürüne zaten yorum yaptınız." });
      var feedback = new ProductFeedback
      {
        Id = Guid.NewGuid(),
        ProductId = model.ProductId,
        Rating = model.Rating,
        Description = model.Comment,
        Name = _findUser?.FullName ?? "Anonim",
      };
      await _UnitOfWork.Repository<ProductFeedback>().AddAsync(feedback);
      await _UnitOfWork.Save(new CancellationToken());
      return Json(new { success = true, message = "Puan ve yorum başarıyla kaydedildi!" });
    }



    [HttpGet]
    [Authorize]
    public async Task<IActionResult> DHLQueryShipment(string referenceId)
    {
      var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

      var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.DHLReferenceId == referenceId && x.AppUserId == userId);

      if (order == null)
        return Forbid();

      var token = await _DHLCargoService.GetAccessTokenAsync();
      var tokenResponse = JsonSerializer.Deserialize<DHLTokenResponse>(token);

      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.jwt))
        return BadRequest("Token alınamadı");

      var client = _httpClientFactory.CreateClient();
      var url = $"https://testapi.mngkargo.com.tr/mngapi/api/standardqueryapi/trackshipment/{referenceId}";

      var request = new HttpRequestMessage(HttpMethod.Get, url);
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenResponse.jwt);
      request.Headers.Add("X-IBM-Client-Id", "cdcfded0c17a2ac3a967bc77c7b1aca5");
      request.Headers.Add("X-IBM-Client-Secret", "7431e3034693fd8118654c9506b5ee19");
      request.Headers.Add("x-api-version", "1.0.0");
      request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

      var response = await client.SendAsync(request);
      var json = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
        return BadRequest("Takip isteği başarısız: " + json);

      return Content(json, "application/json");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> YurticiQueryShipment(Guid orderid)
    {
      try
      {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var order = await _UnitOfWork.Repository<OrderMarket>().Entities.FirstOrDefaultAsync(x => x.Id == orderid && x.AppUserId == userId);

        if (order == null)
          return Forbid();

        if (order == null || string.IsNullOrEmpty(order.YurticiCargoKey)) return Json(new { success = false, message = "Sipariş veya CargoKey bulunamadı." });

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

        if (detail == null) return Json(new { success = false, message = "Kargo sorgu detayı bulunamadı." });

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


  }
}
