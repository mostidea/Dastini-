using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shift_System.Domain.Entities.Tables;
using Shift_System.Persistence.Contexts;
using System.Text.Json;

namespace Shift_System_UI.Data
{
    public static class SeedData
    {
        public static async Task SeedDatabaseAsync(ApplicationDbContext dbContext)
        {
            // 📌 Eğer veritabanı yoksa oluştur
            await dbContext.Database.MigrateAsync();

            // **Kategorileri kontrol et, eksikse ekle**
            if (!dbContext.Categories.Any())
            {
                dbContext.Categories.AddRange(new[]
                {
                    new Category { Id = Guid.NewGuid(), Name = "Elektronik", CreatedDate = DateTime.Now },
                    new Category { Id = Guid.NewGuid(), Name = "Giyim", CreatedDate = DateTime.Now },
                    new Category { Id = Guid.NewGuid(), Name = "Ev & Yaşam", CreatedDate = DateTime.Now }
                });
            }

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
            }

            // **Admin rolü kontrol et, eksikse ekle**
            if (!dbContext.Roles.Any(x => x.Name == "Admin"))
            {
                dbContext.Roles.Add(new IdentityRole
                {
                    Id = "278A2E33-8BA7-465F-A478-08DD4054B2A4",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                });
            }

            // **Eğer şehirler zaten eklenmişse işlemi sonlandır**
            if (dbContext.Cities.Any()) return;

            // 📌 JSON Dosyasının yolu
            string jsonPath = Path.Combine("Data", "citiesanddistricts.json");
            if (!File.Exists(jsonPath)) return;

            // 📌 JSON dosyasını oku
            var jsonData = await File.ReadAllTextAsync(jsonPath);

            // 📌 JSON Deserializasyonu
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var provinces = JsonSerializer.Deserialize<List<ProvinceData>>(jsonData, options);

            if (provinces == null || !provinces.Any()) return;

            // 📌 Verileri ekleme işlemi
            foreach (var province in provinces)
            {
                if (string.IsNullOrWhiteSpace(province.Name)) continue;

                // Şehir zaten var mı kontrol et
                var existingCity = await dbContext.Cities.FirstOrDefaultAsync(c => c.Name == province.Name);
                if (existingCity != null) continue;

                var city = new City
                {
                    Id = Guid.NewGuid(),
                    Name = province.Name,
                    Lat = null,  // JSON içinde varsa kullanılabilir
                    Long = null
                };

                await dbContext.Cities.AddAsync(city);
                await dbContext.SaveChangesAsync();

                if (province.Towns != null)
                {
                    foreach (var town in province.Towns)
                    {
                        if (string.IsNullOrWhiteSpace(town.Name)) continue;

                        // İlçe zaten var mı kontrol et
                        var existingDistrict = await dbContext.Districts
                            .FirstOrDefaultAsync(d => d.Name == town.Name && d.CityId == city.Id);
                        if (existingDistrict != null) continue;

                        var district = new District
                        {
                            Id = Guid.NewGuid(),
                            Name = town.Name, // **İlçe burada ekleniyor**
                            CityId = city.Id
                        };

                        await dbContext.Districts.AddAsync(district);
                        await dbContext.SaveChangesAsync();

                        if (town.Districts != null)
                        {
                            foreach (var districtData in town.Districts)
                            {
                                if (districtData.Quarters != null)
                                {
                                    foreach (var quarter in districtData.Quarters)
                                    {
                                        if (string.IsNullOrWhiteSpace(quarter.Name)) continue;

                                        // Mahalle zaten var mı kontrol et
                                        var existingNeighbourhood = await dbContext.Neighbourhoods
                                            .FirstOrDefaultAsync(n => n.Name == quarter.Name && n.DistrictId == district.Id);
                                        if (existingNeighbourhood != null) continue;

                                        var neighbourhood = new Neighbourhood
                                        {
                                            Id = Guid.NewGuid(),
                                            Name = quarter.Name, // **Mahalle burada ekleniyor**
                                            DistrictId = district.Id
                                        };

                                        await dbContext.Neighbourhoods.AddAsync(neighbourhood);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // 📌 Değişiklikleri kaydet
            await dbContext.SaveChangesAsync();
        }
    }

    // JSON Veri Modeli
    public class ProvinceData
    {
        public string Name { get; set; }
        public List<TownData> Towns { get; set; } = new();
    }

    public class TownData
    {
        public string Name { get; set; }
        public List<DistrictData> Districts { get; set; } = new();
    }

    public class DistrictData
    {
        public string Name { get; set; }
        public List<QuarterData> Quarters { get; set; } = new();
    }

    public class QuarterData
    {
        public string Name { get; set; }
    }
}
