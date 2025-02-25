using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        private readonly GoogleGeocodingService _geocodingService;

        public UserController(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, GoogleGeocodingService geocodingService)
        {
            _UnitOfWork = unitOfWork;
            _UserManager = userManager;
            _geocodingService = geocodingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = await _UnitOfWork.Repository<Address>().Entities
                .Include(x => x.City).Include(x => x.District).Where(x => x.AppUserId == _UserId).ToListAsync();
            var cities = await _UnitOfWork.Repository<City>().Entities.ToListAsync();
            var marketOrders = await _UnitOfWork.Repository<OrderMarket>().Entities.Where(x => x.AppUserId == _UserId)
                .Include(x => x.OperationType).OrderByDescending(x => x.CreatedDate).ToListAsync();
            var loggedInUser = await _UserManager.FindByIdAsync(_UserId);
            var model = new AddressViewModel
            {
                Addresses = addresses,
                Cities = cities,
                MarketOrders = marketOrders,
                LoggedInUser = loggedInUser
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddAddress([FromBody] AddressDto model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Geçersiz veri! Lütfen tüm alanları doldurun." });

            if (model.CityId == Guid.Empty || model.DistrictId == Guid.Empty)
                return Json(new { success = false, message = "Lütfen şehir ve ilçe seçiniz." });

            var fullAddress = $"{model.AddressLine1}, {model.DistrictId}, {model.CityId}";  
            var coordinates = await _geocodingService.GetCoordinatesAsync(fullAddress);

            var newAddress = new Address
            {
                Name = model.Name,
                AppUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                AddressLine1 = model.AddressLine1,
                CityId = model.CityId,
                DistrictId = model.DistrictId,
                PostalCode = model.PostalCode,
                Latitude = coordinates.Latitude,   
                Longitude = coordinates.Longitude  
            };

            await _UnitOfWork.Repository<Address>().AddAsync(newAddress);
            await _UnitOfWork.Save(new CancellationToken());

            return Json(new { success = true, message = "Adres başarıyla eklendi!" });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateAddress([FromBody] AddressDto model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = Messages.Invalid_Input_TR });

            if (!model.Id.HasValue)
                return Json(new { success = false, message = "Adres ID bulunamadı!" });

            var existingAddress = await _UnitOfWork.Repository<Address>().GetByIdAsync(model.Id.Value);
            if (existingAddress == null)
                return Json(new { success = false, message = Messages.Data_Not_Found_TR });

            var fullAddress = $"{model.AddressLine1}, {model.DistrictId}, {model.CityId}";
            var coordinates = await _geocodingService.GetCoordinatesAsync(fullAddress);

            existingAddress.AddressLine1 = model.AddressLine1;
            existingAddress.Name = model.Name;
            existingAddress.CityId = model.CityId;
            existingAddress.DistrictId = model.DistrictId;
            existingAddress.PostalCode = model.PostalCode;
            existingAddress.Latitude = coordinates.Latitude ?? existingAddress.Latitude;  // Yeni koordinatlar eklendi
            existingAddress.Longitude = coordinates.Longitude ?? existingAddress.Longitude;

            await _UnitOfWork.Repository<Address>().UpdateAsync(existingAddress);
            await _UnitOfWork.Save(new CancellationToken());

            return Json(new { success = true, message = Messages.Updated_Success_TR });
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

            var districts = await _UnitOfWork.Repository<District>().Entities
                .Where(d => d.CityId == cityId)
                .ToListAsync();

            return Json(districts);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(Guid id)
        {
            var address = await _UnitOfWork.Repository<Address>().Entities
                .Include(a => a.City)
                .Include(a => a.District)
                .FirstOrDefaultAsync(a => a.Id == id);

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
                postalCode = address.PostalCode
            });
        }


    }
}
