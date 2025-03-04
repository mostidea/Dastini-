using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Models;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;

namespace Shift_System_UI.Data
{
    public static class SeedData
    {
        public static async Task SeedDatabaseAsync(ApplicationDbContext dbContext)
        {
            // 📌 Eğer veritabanı yoksa oluştur
            await dbContext.Database.MigrateAsync();

            // 📌 ModulePackages kontrolü ve eklenmesi
            if (!dbContext.ModulePackages.Any())
            {
                dbContext.ModulePackages.AddRange(new[]
                {
            new ModulePackage { Name = "Barkod" },
            new ModulePackage { Name = "Fatura" },
            new ModulePackage { Name = "Kargo" }
        });

                await dbContext.SaveChangesAsync(); // 📌 Kaydetmeyi unutma!
            }

            // 📌 Kategorileri kontrol et ve ekle
            if (!dbContext.Categories.Any())
            {
                dbContext.Categories.AddRange(new[]
                {
            new Category { Name = "Elektronik" },
            new Category { Name = "Giyim" },
            new Category { Name = "Ev & Yaşam" }
        });

                await dbContext.SaveChangesAsync();
            }

            // 📌 OperationTypes kontrolü ve eklenmesi
            if (!dbContext.OperationTypes.Any())
            {
                dbContext.OperationTypes.AddRange(new[]
                {
            new OperationType { Id = Guid.Parse("278A2E33-8BA7-465F-A478-08DD4054B2A4"), Name = "Sipariş Tamamlandı" },
            new OperationType { Id = Guid.Parse("4A34AE67-9B15-4CB7-A477-08DD4054B2A4"), Name = "Beklemede" },
            new OperationType { Id = Guid.Parse("278A2E33-8BA7-465F-A478-08DD4054B2A1"), Name = "Sipariş Reddedildi" },
            new OperationType { Id = Guid.Parse("89dbd569-4806-47a1-837b-88e741bc2338"), Name = "Talep Kapandı" },
            new OperationType { Id = Guid.Parse("443c06c8-b35a-4078-8380-b808256263ac"), Name = "Yeni Talep" },
            new OperationType { Id = Guid.Parse("8e263287-e71b-4dab-8c6d-d82cce820b28"), Name = "Talep Yanıtlandı" },
            new OperationType { Id = Guid.Parse("4b697d6f-56b5-4293-65eb-08dd4766adc6"), Name = "Aktif" },
            new OperationType { Id = Guid.Parse("02a85b97-44bf-468e-a851-cc25491f0b08"), Name = "Pasif" },
            new OperationType { Id = Guid.Parse("69d9d78a-c71e-4ee7-a8f5-44325a7b792a"), Name = "Stok Ürün Siparişi" }
        });

                await dbContext.SaveChangesAsync();
            }

            // 📌 Admin rolü eklenmesi
            if (!dbContext.Roles.Any(x => x.Name == "Admin"))
            {
                dbContext.Roles.Add(new IdentityRole
                {
                    Id = "278A2E33-8BA7-465F-A478-08DD4054B2A4",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                });

                await dbContext.SaveChangesAsync();
            }

            // 📌 Şehirler kontrolü (Eğer zaten ekliyse işlemi durdur)
            if (dbContext.Cities.Any()) return;

            // 📌 JSON Dosyasının yolu
            string jsonPath = Path.Combine("Data", "citiesanddistricts.json");
            if (!File.Exists(jsonPath)) return;

            // 📌 JSON dosyasını oku
            var jsonData = await File.ReadAllTextAsync(jsonPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var provinces = JsonSerializer.Deserialize<List<ProvinceDataModel>>(jsonData, options);

            if (provinces == null || !provinces.Any()) return;

            // 📌 Verileri ekleme işlemi
            foreach (var province in provinces)
            {
                if (string.IsNullOrWhiteSpace(province.Name)) continue;

                // 📌 Şehir zaten var mı kontrol et
                var existingCity = await dbContext.Cities.FirstOrDefaultAsync(c => c.Name == province.Name);
                if (existingCity != null) continue;

                var city = new City { Id = Guid.NewGuid(), Name = province.Name, Lat = null, Long = null };
                await dbContext.Cities.AddAsync(city);
                await dbContext.SaveChangesAsync(); // 📌 Kaydet

                if (province.Towns != null)
                {
                    foreach (var town in province.Towns)
                    {
                        if (string.IsNullOrWhiteSpace(town.Name)) continue;

                        var existingDistrict = await dbContext.Districts
                            .FirstOrDefaultAsync(d => d.Name == town.Name && d.CityId == city.Id);
                        if (existingDistrict != null) continue;

                        var district = new District { Id = Guid.NewGuid(), Name = town.Name, CityId = city.Id };
                        await dbContext.Districts.AddAsync(district);
                        await dbContext.SaveChangesAsync(); // 📌 Kaydet

                        if (town.Districts != null)
                        {
                            foreach (var districtData in town.Districts)
                            {
                                if (districtData.Quarters != null)
                                {
                                    foreach (var quarter in districtData.Quarters)
                                    {
                                        if (string.IsNullOrWhiteSpace(quarter.Name)) continue;

                                        var existingNeighbourhood = await dbContext.Neighbourhoods
                                            .FirstOrDefaultAsync(n => n.Name == quarter.Name && n.DistrictId == district.Id);
                                        if (existingNeighbourhood != null) continue;

                                        var neighbourhood = new Neighbourhood { Id = Guid.NewGuid(), Name = quarter.Name, DistrictId = district.Id };
                                        await dbContext.Neighbourhoods.AddAsync(neighbourhood);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // 📌 Tüm değişiklikleri kaydet
            await dbContext.SaveChangesAsync();
        }

    }
}
