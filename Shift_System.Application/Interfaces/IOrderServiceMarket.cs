using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IOrderServiceMarket
    {
        Task<(bool Success, string Message, Guid? OrderId)> AddOrder(Guid? addressId, Guid? cityId, Guid? districtId, Guid? neighbourhoodId, string? addressLine1, string? postalCode, string? fullname, string? email, string? phone);
    }

    public class OrderServiceMarket : IOrderServiceMarket
    {
        private const string BasketMarketSessionKey = "BasketMarket";
        private readonly IUnitOfWork _UnitOfWork;
        private readonly GeoLocationService _GeoLocationService;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        public OrderServiceMarket(GeoLocationService geoLocationService, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
        {
            _GeoLocationService = geoLocationService;
            _HttpContextAccessor = httpContextAccessor;
            _UnitOfWork = unitOfWork;
        }


        public async Task<(bool Success, string Message, Guid? OrderId)> AddOrder(Guid? addressId, Guid? cityId, Guid? districtId, Guid? neighbourhoodId, string? addressLine1, string? postalCode, string? fullname, string? email, string? phone)
        {
            var userId = _HttpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isUserLoggedIn = !string.IsNullOrEmpty(userId);

            var basket = _HttpContextAccessor.HttpContext?.Session.GetObjectFromJson<List<BasketItem>>(BasketMarketSessionKey);
            if (basket == null || !basket.Any())
            {
                return (false, "Sepetiniz Boş!", null);
            }

            if (isUserLoggedIn && addressId == null)
            {
                return (false, "Lütfen Adres Seçiniz!", null);
            }

            double? latitude = null;
            double? longitude = null;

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
                {
                    return (false, "Lütfen tüm adres bilgilerini doldurunuz!", null);
                }

                var cityName = await _UnitOfWork.Repository<City>().Entities.Where(c => c.Id == cityId).Select(c => c.Name).FirstOrDefaultAsync();
                var districtName = await _UnitOfWork.Repository<District>().Entities.Where(d => d.Id == districtId).Select(d => d.Name).FirstOrDefaultAsync();
                var neighbourhoodName = await _UnitOfWork.Repository<Neighbourhood>().Entities.Where(n => n.Id == neighbourhoodId).Select(n => n.Name).FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(cityName) || string.IsNullOrEmpty(districtName) || string.IsNullOrEmpty(neighbourhoodName))
                {
                    return (false, "Adres bilgileri eksik veya hatalı!", null);
                }

                var fullAddress = $"{addressLine1}, {neighbourhoodName}, {districtName}, {cityName}, Türkiye";
                var coordinates = await _GeoLocationService.GetCoordinatesAsync(fullAddress);
                latitude = coordinates?.Latitude;
                longitude = coordinates?.Longitude;
            }

            // 📌 **Mağaza Kontrolü ve Stok Durumu**
            var nearestStoreId = await FindNearestStore(latitude, longitude);

            bool isStockAvailable = true;
            foreach (var item in basket)
            {
                var stock = await _UnitOfWork.Repository<ProductStockOfStore>().Entities
                    .Where(ps => ps.StoreId == nearestStoreId && ps.ProductId == item.ProductId && ps.ProductVariantId == item.ProductVariantId)
                    .Select(ps => ps.Quantity)
                    .FirstOrDefaultAsync();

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
                TotalPrice = basket.Sum(item => item.Price * item.Quantity),
                StoreId = isStockAvailable ? nearestStoreId : null, // 📌 **Eğer stok yetersizse, StoreId null olacak**
                Description = isStockAvailable ? null : "Yetersiz stoktan dolayı iptal edildi",
                OperationTypeId = Guid.Parse(StaticValueHelpers.OrderWaitingOperationTypeId)
            };

            await _UnitOfWork.Repository<OrderMarket>().AddAsync(order);

            // 📌 **Sipariş Detaylarını (OrderDetailMarket) Kaydet**
            foreach (var item in basket)
            {
                var orderDetail = new OrderDetailMarket
                {
                    OrderMarketId = order.Id,
                    ProductId = item.ProductId,
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                await _UnitOfWork.Repository<OrderDetailMarket>().AddAsync(orderDetail);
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
            return (true, isStockAvailable ? "Siparişiniz başarıyla oluşturuldu!" : "Siparişiniz yetersiz stok nedeniyle iptal edildi!", order.Id);
        }


        private async Task<Guid?> FindNearestStore(double? latitude, double? longitude)
        {
            if (latitude == null || longitude == null) return null;

            var stores = await _UnitOfWork.Repository<Store>().Entities.Where(s => s.Latitude != null && s.Longitude != null)
                .ToListAsync();

            var nearestStore = stores
                .OrderBy(s => GetDistance(latitude.Value, longitude.Value, s.Latitude.Value, s.Longitude.Value))
                .FirstOrDefault();

            return nearestStore?.Id;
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

    }
}
