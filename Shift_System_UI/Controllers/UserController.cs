using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;

namespace Shift_System_UI.Controllers
{
    public class UserController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly UserManager<AppUser> _UserManager; // Identity'den UserManager eklendi

        public UserController(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            _UnitOfWork = unitOfWork;
            _UserManager = userManager; // Kullanıcıyı almak için UserManager kullanacağız
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var _UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var addresses = await _UnitOfWork.Repository<Address>().Entities.Include(x => x.City)
    .Include(x => x.District).Where(x => x.AppUserId == _UserId).ToListAsync();
            var cities = await _UnitOfWork.Repository<City>().Entities.ToListAsync();
            var marketOrders = await _UnitOfWork.Repository<OrderMarket>().Entities.Where(x => x.AppUserId == _UserId).ToListAsync();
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

            var newAddress = new Address
            {
                Name= model.Name,
                AppUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                AddressLine1 = model.AddressLine1,
                CityId = model.CityId,
                DistrictId = model.DistrictId,
                PostalCode = model.PostalCode
            };

            await _UnitOfWork.Repository<Address>().AddAsync(newAddress);
            await _UnitOfWork.Save(new CancellationToken());

            return Json(new { success = true, message = "Adres başarıyla eklendi!" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAddress([FromBody] AddressDto model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Geçersiz veri! Lütfen tüm alanları doldurun." });

            if (!model.Id.HasValue)
                return Json(new { success = false, message = "Adres ID bulunamadı!" });

            var existingAddress = await _UnitOfWork.Repository<Address>().GetByIdAsync(model.Id.Value);
            if (existingAddress == null)
                return Json(new { success = false, message = "Adres bulunamadı!" });

            existingAddress.AddressLine1 = model.AddressLine1;
            existingAddress.Name = model.Name;
            existingAddress.CityId = model.CityId;
            existingAddress.DistrictId = model.DistrictId;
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
                return Json(new { success = false, message = "Adres bulunamadı!" });

            await _UnitOfWork.Repository<Address>().DeleteAsync(address);
            await _UnitOfWork.Save(new CancellationToken());

            return Json(new { success = true, message = "Adres başarıyla silindi!" });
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


        public class AddressViewModel
        {
            public List<Address> Addresses { get; set; }
            public List<City> Cities { get; set; }
            public List<OrderMarket> MarketOrders { get; set; }
            public AppUser LoggedInUser { get; set; } // Login olan kullanıcıyı buraya ekledik
        }


    }
}
