using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Application.Repositories;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Shared.Helpers;

namespace Shift_System.Application.Interfaces
{
    public interface IUserCreateService
    {
        Task<(bool Success, string Message)> CreateUserAsync(CreateUserViewModel model, string currentUsername, string currentUserId);
    }
    public class UserCreateService : IUserCreateService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly UserManager<AppUser> _UserManager;
        private readonly RoleManager<IdentityRole> _RoleManager;
        private readonly GeoLocationService _GeoLocationService;
        public UserCreateService(UserManager<AppUser> userManager,
                                RoleManager<IdentityRole> roleManager,
                                IUnitOfWork unitOfWork,
                                GeoLocationService geoLocationService)
        {
            _UserManager = userManager;
            _RoleManager = roleManager;
            _UnitOfWork = unitOfWork;
            _GeoLocationService = geoLocationService;
        }

        public async Task<(bool Success, string Message)> CreateUserAsync(CreateUserViewModel model, string currentUsername, string currentUserId)
        {
            var superAdmin = await _UserManager.FindByNameAsync(currentUsername);
            var existingUserByUsername = await _UserManager.FindByNameAsync(model.Username);
            if (existingUserByUsername != null)
            {
                return (false, Messages.User_Already_Exists_TR);
            }

            var existingUserByEmail = await _UserManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail != null)
            {
                return (false, Messages.Email_Already_Exists_TR);
            }

            var existingUserByPhoneNumber = await _UserManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
            if (existingUserByPhoneNumber != null)
            {
                return (false, Messages.Phone_Already_Exists_TR);
            }

            var user = new AppUser
            {
                Status = true,
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName,
                FirstLogin = true
            };

            var result = await _UserManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.RoleName))
                {
                    var roleExists = await _RoleManager.RoleExistsAsync(model.RoleName);
                    if (roleExists)
                    {
                        await _UserManager.AddToRoleAsync(user, model.RoleName);
                    }
                }

                if (model.IsStore == true)
                {
                    // Şehir, ilçe, mahalle isimlerini veritabanından al
                    var cityName = await _UnitOfWork.Repository<City>().Entities
                        .Where(c => c.Id == model.CityId)
                        .Select(c => c.Name)
                        .FirstOrDefaultAsync();

                    var districtName = await _UnitOfWork.Repository<District>().Entities
                        .Where(d => d.Id == model.DistrictId)
                        .Select(d => d.Name)
                        .FirstOrDefaultAsync();

                    var neighbourhoodName = await _UnitOfWork.Repository<Neighbourhood>().Entities
                        .Where(n => n.Id == model.NeighbourhoodId)
                        .Select(n => n.Name)
                        .FirstOrDefaultAsync();

                    if (string.IsNullOrEmpty(cityName) || string.IsNullOrEmpty(districtName) || string.IsNullOrEmpty(neighbourhoodName))
                    {
                        return (false, "Adres bilgileri eksik veya hatalı!");
                    }

                    // Tam adres oluştur
                    var fullAddress = $"{model.Address}, {neighbourhoodName}, {districtName}, {cityName}, Türkiye";
                    var coordinates = await _GeoLocationService.GetCoordinatesAsync(fullAddress);

                    if (coordinates == null)
                    {
                        return (false, "Adres koordinatları bulunamadı. Lütfen geçerli bir adres giriniz.");
                    }

                    // Mağazayı kaydet
                    var store = new Store
                    {
                        CityId = model.CityId,
                        DistrictId = model.DistrictId,
                        NeighbourhoodId = model.NeighbourhoodId,
                        UserId = user.Id,
                        TaxNumber = model.TaxNumber,
                        Name = model.StoreName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        TaxOffice = model.TaxOffice,
                        PostalCode = model.PostalCode,
                        Latitude = coordinates?.Latitude,
                        Longitude = coordinates?.Longitude
                    };

                    try
                    {
                        await _UnitOfWork.Repository<Store>().AddAsync(store);
                        await _UnitOfWork.Save(new CancellationToken());

                        return (true, Messages.User_Created_Successfully_TR);
                    }
                    catch (Exception ex)
                    {
                        return (false, "Mağaza kaydedilemedi! Hata: " + ex.Message);
                    }

                }

                return (true, Messages.User_Created_Successfully_TR);
            }
            else
            {
                var errorMessages = string.Join(" ", result.Errors.Select(e => e.Description));
                return (false, "Kullanıcı kaydedilemedi: " + errorMessages);
            }
        }



    }
}
