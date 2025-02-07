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
                new OperationType { Id = Guid.Parse("8e263287-e71b-4dab-8c6d-d82cce820b28"), Name = "Talep Yanıtlandı" }
                });
            }

            var AdminRoleCheck = dbContext.Roles.Where(x => x.Name == "Admin");
            if (!AdminRoleCheck.Any())
            {
                dbContext.Roles.AddRange(new[]
                {   new IdentityRole { Id = "278A2E33-8BA7-465F-A478-08DD4054B2A4", Name = "Admin", NormalizedName="ADMIN" },
                  new IdentityRole { Id = "451d3d03-78e9-48cb-8f0f-d4342e21cd1f", Name = "User", NormalizedName="USER" },
                  new IdentityRole { Id = "0d6fc4fc-e2d6-4c57-bc37-02f5f5ef2d46", Name = "Products", NormalizedName="PRODUCTS" }

                });
            }

            if (!dbContext.Cities.Any()) // Eğer daha önce iller eklenmemişse ekle
            {
                string[] turkeyCities= new string[]
                {
        "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Amasya", "Ankara", "Antalya", "Artvin", "Aydın", "Balıkesir",
        "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale", "Çankırı", "Çorum", "Denizli",
        "Diyarbakır", "Edirne", "Elazığ", "Erzincan", "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkari",
        "Hatay", "Isparta", "Mersin", "İstanbul", "İzmir", "Kars", "Kastamonu", "Kayseri", "Kırklareli", "Kırşehir",
        "Kocaeli", "Konya", "Kütahya", "Malatya", "Manisa", "Kahramanmaraş", "Mardin", "Muğla", "Muş", "Nevşehir",
        "Niğde", "Ordu", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas", "Tekirdağ", "Tokat",
        "Trabzon", "Tunceli", "Şanlıurfa", "Uşak", "Van", "Yozgat", "Zonguldak", "Aksaray", "Bayburt", "Karaman",
        "Kırıkkale", "Batman", "Şırnak", "Bartın", "Ardahan", "Iğdır", "Yalova", "Karabük", "Kilis", "Osmaniye",
        "Düzce"
                };
                var cityList = turkeyCities.Select(city => new City
                {
                    Id = Guid.NewGuid(), // Rastgele ID oluştur
                    Name = city // Şehir adını ata
                }).ToList();
                dbContext.Cities.AddRange(cityList); // Tüm şehirleri ekle
            }


            //// **Alt kategorileri kontrol et, eksikse ekle**
            //if (!dbContext.SubCategories.Any())
            //{
            //    dbContext.SubCategories.AddRange(new[]
            //    { 
            //    new SubCategory { Id = Guid.NewGuid(), Name = "Telefon", CategoryId = dbContext.Categories.First().Id, CreatedDate = DateTime.Now },
            //    new SubCategory { Id = Guid.NewGuid(), Name = "Bilgisayar", CategoryId = dbContext.Categories.First().Id, CreatedDate = DateTime.Now },
            //    new SubCategory { Id = Guid.NewGuid(), Name = "Ayakkabı", CategoryId = dbContext.Categories.Skip(1).First().Id, CreatedDate = DateTime.Now }
            //});
            //}

            //// **Örnek bir ürün ekleyelim (Eğer ürün yoksa)**
            //if (!dbContext.Products.Any())
            //{
            //    dbContext.Products.Add(new Product
            //    {
            //        Id = Guid.NewGuid(),
            //        Name = "Örnek Telefon",
            //        Description = "Bu bir örnek üründür.",
            //        SubCategoryId = dbContext.SubCategories.First().Id,
            //        CreatedDate = DateTime.Now
            //    });
            //}

            // **Değişiklikleri kaydet**
            await dbContext.SaveChangesAsync();
        }
    }
}
