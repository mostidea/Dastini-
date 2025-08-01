using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
  public interface IOrderServiceMarket
  {
    Task<(bool Success, string Message, string? OrderId)> AddOrder(Guid? addressId, Guid? cityId, Guid? districtId, Guid? neighbourhoodId, string? addressLine1, string? postalCode, string? fullname, string? email, string? phone);
    Task<(List<OrderMarket> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(int page, string searchOrderNumber, int pageSize, string sortColumn, string sortOrder);
    Task<List<OrderDetailMarket>> GetOrderDetailsByIdAsync(Guid id);
  }

  public class OrderServiceMarket : IOrderServiceMarket
  {
    private const string BasketMarketSessionKey = "BasketMarket";
    private readonly IUnitOfWork _UnitOfWork;
    private readonly GeoLocationService _GeoLocationService;
    private readonly IHttpContextAccessor _HttpContextAccessor;
    private readonly IHubContext<NotificationHub> _HubContext;
    public OrderServiceMarket(IHubContext<NotificationHub> hubContext, GeoLocationService geoLocationService, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
    {
      _GeoLocationService = geoLocationService;
      _HttpContextAccessor = httpContextAccessor;
      _UnitOfWork = unitOfWork;
      _HubContext = hubContext;
    }

    public async Task<(bool Success, string Message, string? OrderId)> AddOrder(Guid? addressId, Guid? cityId, Guid? districtId, Guid? neighbourhoodId, string? addressLine1, string? postalCode, string? fullname, string? email, string? phone)
    {
      var userId = _HttpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
      bool isUserLoggedIn = !string.IsNullOrEmpty(userId);

      var basket = _HttpContextAccessor.HttpContext?.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
      if (basket == null || !basket.Any())
        return (false, "Sepetiniz Boş!", null);

      if (isUserLoggedIn && addressId == null)
        return (false, "Lütfen Adres Seçiniz!", null);

      double? latitude = null, longitude = null;

      if (isUserLoggedIn)
      {
        var address = await _UnitOfWork.Repository<Address>().Entities.FirstOrDefaultAsync(x => x.Id == addressId);
        if (address != null)
        {
          latitude = address.Latitude;
          longitude = address.Longitude;
        }
      }
      else
      {
        if (cityId == null || districtId == null || neighbourhoodId == null || string.IsNullOrEmpty(addressLine1) || string.IsNullOrEmpty(postalCode))
          return (false, "Lütfen tüm adres bilgilerini doldurunuz!", null);

        var cityName = await _UnitOfWork.Repository<City>().Entities.Where(c => c.Id == cityId).Select(c => c.Name).FirstOrDefaultAsync();
        var districtName = await _UnitOfWork.Repository<District>().Entities.Where(d => d.Id == districtId).Select(d => d.Name).FirstOrDefaultAsync();
        var neighbourhoodName = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.Id == neighbourhoodId).Select(n => n.Name).FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(cityName) || string.IsNullOrEmpty(districtName) || string.IsNullOrEmpty(neighbourhoodName))
          return (false, "Adres bilgileri eksik veya hatalı!", null);

        var fullAddress = $"{addressLine1}, {neighbourhoodName}, {districtName}, {cityName}, Türkiye";
        var coordinates = await _GeoLocationService.GetCoordinatesAsync(fullAddress);
        latitude = coordinates?.Latitude;
        longitude = coordinates?.Longitude;
      }

      var nearestStoreId = await FindNearestStore(latitude, longitude);

      var campaignList = await _UnitOfWork.Repository<Campaign>().Entities.ToListAsync();
      foreach (var item in basket)
      {
        var variant = await _UnitOfWork.Repository<ProductVariant>().Entities.Include(v => v.Product).FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);

        if (variant != null)
        {
          var product = variant.Product;
          var productDiscount = product.Discount ?? 0;
          var campaignDiscount = campaignList.FirstOrDefault(c => c.SubCategoryId == product.SubCategoryId || c.BrandId == product.BrandId)?.DiscountRate ?? 0;

          var totalDiscount = productDiscount + campaignDiscount;
          var originalPrice = Convert.ToDecimal(variant.Price);
          var discountedPrice = originalPrice * (1 - (decimal)totalDiscount / 100);

          item.OriginalPrice = originalPrice;
          item.DiscountedPrice = Math.Round(discountedPrice, 2);
          item.TotalDiscountRate = totalDiscount;
          item.Price = item.DiscountedPrice;
        }
      }

      bool isStockAvailable = true;
      foreach (var item in basket)
      {
        var stock = await _UnitOfWork.Repository<ProductStockOfStore>().Entities.Where(ps => ps.StoreId == nearestStoreId && ps.ProductId == item.ProductId && ps.ProductVariantId == item.ProductVariantId)
            .Select(ps => ps.Quantity).FirstOrDefaultAsync();

        if (stock < item.Quantity)
        {
          isStockAvailable = false;
          break;
        }
      }

      var order = new OrderMarket
      {
        OrderNumber = await GenerateOrderNumber(),
        AppUserId = isUserLoggedIn ? userId : null,
        AddressId = isUserLoggedIn ? addressId : null,
        CityId = isUserLoggedIn ? null : cityId,
        DistrictId = isUserLoggedIn ? null : districtId,
        NeighbourhoodId = isUserLoggedIn ? null : neighbourhoodId,
        AddressLine1 = isUserLoggedIn ? null : addressLine1,
        PostalCode = isUserLoggedIn ? null : postalCode,
        FullName = isUserLoggedIn ? null : fullname,
        Email = isUserLoggedIn ? null : email,
        PhoneNumber = isUserLoggedIn ? null : phone,
        Latitude = latitude,
        Longitude = longitude,
        TotalPrice = basket.Sum(item => item.DiscountedPrice * item.Quantity),
        StoreId = isStockAvailable ? nearestStoreId : null,
        Description = isStockAvailable ? null : "Yetersiz stoktan dolayı iptal edildi",
        OperationTypeId = Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId)
      };

      await _UnitOfWork.Repository<OrderMarket>().AddAsync(order);

      foreach (var item in basket)
      {
        var detail = new OrderDetailMarket
        {
          OrderMarketId = order.Id,
          ProductId = item.ProductId,
          ProductVariantId = item.ProductVariantId,
          Quantity = item.Quantity,
          UnitPrice = item.DiscountedPrice
        };
        await _UnitOfWork.Repository<OrderDetailMarket>().AddAsync(detail);
      }

      if (isStockAvailable && nearestStoreId != null)
      {
        foreach (var item in basket)
        {
          var stockEntity = await _UnitOfWork.Repository<ProductStockOfStore>().Entities.FirstOrDefaultAsync(ps => ps.StoreId == nearestStoreId && ps.ProductId == item.ProductId && ps.ProductVariantId == item.ProductVariantId);

          if (stockEntity != null)
          {
            stockEntity.Quantity = Math.Max(stockEntity.Quantity - item.Quantity, 0);
            await _UnitOfWork.Repository<ProductStockOfStore>().UpdateAsync(stockEntity);
          }
        }
      }

      if (order.StoreId != null)
      {
        var storeOwnerId = await _UnitOfWork.Repository<Store>().Entities.Where(x => x.Id == order.StoreId).Select(x => x.UserId).FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(storeOwnerId))
        {
          var _message = $"{order.OrderNumber} Numaralı Market Siparişi Geldi!";
          var notifi = new Notification
          {
            Description = _message,
            AppUserId = storeOwnerId,
            DataId = order.Id,
            OperationTypeId = Guid.Parse(StaticValueHelpers.NewMarketOrderOperationTypeId),
          };
          await _UnitOfWork.Repository<Notification>().AddAsync(notifi);
          //await _HubContext.Clients.User(storeOwnerId).SendAsync("ReceiveNotification", _message);
        }
      }

      try
      {
        await _UnitOfWork.Save(new CancellationToken());
      }
      catch (Exception ex)
      {
        return (false, $"Sipariş kaydedilirken bir hata oluştu: {ex.Message}", null);
      }

      _HttpContextAccessor.HttpContext.Session.Remove(BasketMarketSessionKey);

      return (true, isStockAvailable ? "Siparişiniz başarıyla oluşturuldu!" : "Siparişiniz yetersiz stok nedeniyle iptal edildi!", order.OrderNumber);
    }

    private async Task<Guid?> FindNearestStore(double? latitude, double? longitude)
    {
      if (latitude == null || longitude == null) return null;
      var basket = _HttpContextAccessor.HttpContext?.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
      if (basket == null || !basket.Any())
        return null;
      var stores = await _UnitOfWork.Repository<Store>().Entities.Where(s => s.Latitude != null && s.Longitude != null).ToListAsync();
      foreach (var store in stores.OrderBy(s => GetDistance(latitude.Value, longitude.Value, s.Latitude.Value, s.Longitude.Value)))
      {
        bool allStockAvailable = true;
        foreach (var item in basket)
        {
          var stock = await _UnitOfWork.Repository<ProductStockOfStore>().Entities.Where(ps => ps.StoreId == store.Id && ps.ProductId == item.ProductId && ps.ProductVariantId == item.ProductVariantId).Select(ps => ps.Quantity).FirstOrDefaultAsync();
          if (stock < item.Quantity)
          {
            allStockAvailable = false;
            break;
          }
        }
        if (allStockAvailable)
          return store.Id;
      }
      return null;
    }

    private double GetDistance(double lat1, double lon1, double lat2, double lon2)
    {
      var R = 6371; // Dünya'nın yarıçapı (km)
      var dLat = (lat2 - lat1) * (Math.PI / 180);
      var dLon = (lon2 - lon1) * (Math.PI / 180);

      var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
              Math.Cos(lat1 * (Math.PI / 180)) * Math.Cos(lat2 * (Math.PI / 180)) *
              Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

      var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
      return R * c;
    }

    private async Task<string> GenerateOrderNumber()
    {
      string orderNumber;
      do
      {
        var todayDate = DateTime.Now.ToString("yyyyMMdd");
        var randomCounter = new Random().Next(1, 9999);
        orderNumber = $"SP{todayDate}-{randomCounter}";
      } while (await _UnitOfWork.Repository<OrderMarket>().Entities.AnyAsync(o => o.OrderNumber == orderNumber));
      return orderNumber;
    }

    public async Task<(List<OrderMarket> Orders, int TotalItems, int TotalPages, int CurrentPage)> GetOrdersAsync(int page, string searchOrderNumber, int pageSize, string sortColumn, string sortOrder)
    {
      string userId = _HttpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
      bool isSuperAdmin = _HttpContextAccessor.HttpContext.User.IsInRole("SuperAdmin");

      var ordersQuery = _UnitOfWork.Repository<OrderMarket>().Entities
          .Include(x => x.OperationType)
          .Include(x => x.Store)  // Store ilişkisinin dahil edildiğinden emin olun
          .Include(x => x.Address).ThenInclude(a => a.City)
          .Include(x => x.Address).ThenInclude(a => a.District)
          .Include(x => x.City)
          .Include(x => x.District)
          .Include(x => x.OrderDetailMarkets).ThenInclude(x => x.Product)
          .AsQueryable();

      if (!isSuperAdmin)
      {
        var store = await _UnitOfWork.Repository<Store>().Entities.FirstOrDefaultAsync(x => x.UserId == userId);
        if (store != null)
        {
          ordersQuery = ordersQuery.Where(x => x.StoreId == store.Id);
        }
      }

      if (!string.IsNullOrWhiteSpace(searchOrderNumber))
      {
        ordersQuery = ordersQuery.Where(x => x.OrderNumber.Contains(searchOrderNumber));
      }

      // 🔹 Desteklenen sıralama sütunlarını listeleyelim:
      List<string> validColumns = new() { "OrderNumber", "CreatedDate", "StoreName", "Status" };

      if (!validColumns.Contains(sortColumn))
      {
        sortColumn = "CreatedDate";
      }

      // 🔹 Özel sıralama işlemleri
      if (sortColumn == "StoreName")
      {
        ordersQuery = sortOrder == "asc"
            ? ordersQuery.OrderBy(x => x.Store.Name)
            : ordersQuery.OrderByDescending(x => x.Store.Name);
      }
      else if (sortColumn == "Status")
      {
        ordersQuery = sortOrder == "asc"
            ? ordersQuery.OrderBy(x => x.OperationType.Name)
            : ordersQuery.OrderByDescending(x => x.OperationType.Name);
      }
      else
      {
        ordersQuery = sortOrder == "asc"
            ? ordersQuery.OrderBy(x => EF.Property<object>(x, sortColumn))
            : ordersQuery.OrderByDescending(x => EF.Property<object>(x, sortColumn));
      }

      int totalItems = await ordersQuery.CountAsync();
      int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

      if (page < 1) page = 1;
      if (totalPages == 0) totalPages = 1;
      if (page > totalPages) page = totalPages;

      var orders = await ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      return (orders, totalItems, totalPages, page);
    }

    public async Task<List<OrderDetailMarket>> GetOrderDetailsByIdAsync(Guid id)
    {
      string userId = _HttpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
      bool isSuperAdmin = _HttpContextAccessor.HttpContext.User.IsInRole("SuperAdmin");

      var orderDetails = await _UnitOfWork.Repository<OrderDetailMarket>().Entities
          .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.City)
          .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.District)
          .Include(x => x.OrderMarket).ThenInclude(x => x.Address).ThenInclude(a => a.Neighbourhood)
          .Include(x => x.OrderMarket).ThenInclude(x => x.City)
          .Include(x => x.OrderMarket).ThenInclude(x => x.District)
          .Include(x => x.OrderMarket).ThenInclude(x => x.Neighbourhood)
          .Include(x => x.Product).ThenInclude(x => x.ProductVariants)
          .Include(x => x.Product).ThenInclude(x => x.ProductImages)
          .Include(x => x.OrderMarket).ThenInclude(x => x.AppUser)
          .Include(x => x.OrderMarket).ThenInclude(x => x.Store)
          .Include(x => x.OrderMarket).ThenInclude(x => x.OperationType)
          .Where(x => x.OrderMarketId == id)
          .ToListAsync();

      if (!orderDetails.Any())
      {
        return new List<OrderDetailMarket>();
      }

      var orderMarket = orderDetails.First().OrderMarket;
      if (!isSuperAdmin)
      {
        var userStore = await _UnitOfWork.Repository<Store>().Entities
            .Where(s => s.UserId == userId)
            .Select(s => s.Id)
            .FirstOrDefaultAsync();

        if (orderMarket.StoreId != userStore)
        {
          return new List<OrderDetailMarket>();
        }
      }

      return orderDetails;
    }

  }
}
