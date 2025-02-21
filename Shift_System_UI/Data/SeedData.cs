using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
                new OperationType { Id = Guid.Parse("02a85b97-44bf-468e-a851-cc25491f0b08"), Name = "Pasif" }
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

            // **Şehirleri kontrol et, eksikse ekle**
            if (!dbContext.Cities.Any())
            {
                // JSON dosyasının yolu; dosya Data klasörü altında yer almalı.
                string jsonPath = Path.Combine("Data", "citiesanddistricts.json");
                if (File.Exists(jsonPath))
                {
                    var jsonData = await File.ReadAllTextAsync(jsonPath);
                    var provinces = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(jsonData);

                    // İllerin Lat ve Long bilgilerini içeren sözlük
                    var cityCoordinates = new Dictionary<string, (string lat, string lon)>
                          {
            {"Adana", ("37.0016", "35.3285")},
            {"Adıyaman", ("37.7648", "38.2768")},
            {"Afyonkarahisar", ("38.7654", "30.5561")},
            {"Ağrı", ("39.7005", "43.0503")},
            {"Aksaray", ("38.3681", "34.0250")},
            {"Amasya", ("40.6531", "35.8345")},
            {"Ankara", ("39.9334", "32.8597")},
            {"Antalya", ("36.8969", "30.7133")},
            {"Ardahan", ("41.1106", "42.7031")},
            {"Artvin", ("41.1823", "41.8183")},
            {"Aydın", ("37.8483", "27.1574")},
            {"Balıkesir", ("39.6480", "27.8872")},
            {"Bartın", ("41.6366", "32.3217")},
            {"Batman", ("37.8804", "41.1344")},
            {"Bayburt", ("40.2511", "40.2242")},
            {"Bilecik", ("40.1500", "29.9783")},
            {"Bingöl", ("38.8833", "40.5072")},
            {"Bitlis", ("38.5971", "42.1363")},
            {"Bolu", ("40.7366", "31.6253")},
            {"Burdur", ("37.7282", "30.2878")},
            {"Bursa", ("40.1826", "29.0665")},
            {"Çanakkale", ("40.1533", "26.4060")},
            {"Çankırı", ("40.6016", "33.6139")},
            {"Çorum", ("40.5951", "34.9536")},
            {"Denizli", ("37.7765", "29.0869")},
            {"Diyarbakır", ("37.9105", "40.2196")},
            {"Düzce", ("40.8420", "30.8801")},
            {"Edirne", ("41.6733", "26.5555")},
            {"Elazığ", ("38.6819", "39.2231")},
            {"Erzincan", ("39.7503", "39.4666")},
            {"Erzurum", ("39.9334", "41.2764")},
            {"Eskişehir", ("39.7761", "30.5228")},
            {"Gaziantep", ("37.0662", "37.3833")},
            {"Giresun", ("40.9132", "38.3973")},
            {"Gümüşhane", ("40.4689", "39.3292")},
            {"Hakkari", ("37.5718", "43.7351")},
            {"Hatay", ("36.2021", "36.1596")},
            {"Iğdır", ("40.6221", "44.0346")},
            {"Isparta", ("37.7642", "30.5555")},
            {"İstanbul", ("41.0082", "28.9784")},
            {"İzmir", ("38.4192", "27.1287")},
            {"Kahramanmaraş", ("37.5736", "36.9370")},
            {"Karabük", ("41.2029", "32.6104")},
            {"Karaman", ("37.1758", "33.2133")},
            {"Kars", ("40.6050", "43.1000")},
            {"Kastamonu", ("41.3870", "33.7830")},
            {"Kayseri", ("38.7314", "35.4786")},
            {"Kırıkkale", ("39.8406", "33.5150")},
            {"Kırklareli", ("41.7333", "27.2275")},
            {"Kırşehir", ("39.1445", "34.1677")},
            {"Kilis", ("37.1915", "37.0732")},
            {"Kocaeli", ("40.7892", "29.9285")},
            {"Konya", ("37.8714", "32.4846")},
            {"Kütahya", ("39.4167", "29.9897")},
            {"Malatya", ("38.4192", "38.3094")},
            {"Manisa", ("38.6194", "27.4289")},
            {"Mardin", ("37.3134", "40.7361")},
            {"Mersin", ("36.8055", "34.6207")},
            {"Muğla", ("37.2153", "28.3638")},
            {"Muş", ("38.9520", "41.7799")},
            {"Nevşehir", ("38.6249", "34.7076")},
            {"Niğde", ("37.9661", "34.6881")},
            {"Ordu", ("40.9833", "37.8700")},
            {"Osmaniye", ("37.0749", "36.2413")},
            {"Rize", ("41.0207", "40.5237")},
            {"Sakarya", ("40.6526", "30.3753")},
            {"Samsun", ("41.2866", "36.33")},
            {"Siirt", ("37.9333", "41.9833")},
            {"Sinop", ("42.0073", "35.1532")},
            {"Sivas", ("39.7488", "37.0051")},
            {"Şanlıurfa", ("37.9333", "38.7930")},
            {"Şırnak", ("37.5000", "42.4000")},
            {"Tekirdağ", ("40.9780", "27.5110")},
            {"Tokat", ("40.3176", "36.8930")},
            {"Trabzon", ("41.0026", "39.7332")},
            {"Tunceli", ("39.1035", "39.5017")},
            {"Uşak", ("38.6837", "29.4082")},
            {"Van", ("38.4192", "43.3663")},
            {"Yalova", ("40.6500", "29.2777")},
            {"Yozgat", ("39.8200", "34.8142")},
            {"Zonguldak", ("41.4564", "31.7984")}
        };

                    if (provinces != null)
                    {
                        foreach (var province in provinces)
                        {
                            var (lat, lng) = cityCoordinates.TryGetValue(province.Key, out var coordinates)
    ? coordinates
    : (string.Empty, string.Empty);

                            var city = new City
                            {
                                Id = Guid.NewGuid(),
                                Name = province.Key,
                                Lat = lat,
                                Long = lng
                            };

                            await dbContext.Cities.AddAsync(city);

                            // İlgili ilin ilçelerini ekliyoruz.
                            foreach (var districtName in province.Value)
                            {
                                var district = new District
                                {
                                    Id = Guid.NewGuid(),
                                    Name = districtName,
                                    CityId = city.Id
                                };
                                await dbContext.Districts.AddAsync(district);
                            }
                        }
                        await dbContext.SaveChangesAsync();
                    }
                }
            }

            // **Değişiklikleri kaydet**
            await dbContext.SaveChangesAsync();
        }
    }
}