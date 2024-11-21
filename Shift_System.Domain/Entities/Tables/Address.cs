using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Address : BaseAuditableEntity
    {

        public string? Title { get; set; } // Ad Soyad
        public string? FullName { get; set; } // Ad Soyad
        public string? AddressLine1 { get; set; } // Adres Satırı 1
        public string? AddressLine2 { get; set; } // Adres Satırı 2 (Opsiyonel)
        public string? City { get; set; } // Şehir
        public string? State { get; set; } // İlçe veya Bölge
        public string? ZipCode { get; set; } // Posta Kodu
        public string? Country { get; set; } // Ülke


        //// AppUser ile ilişki
        //public string UserId { get; set; } // AppUser tablosundaki Id ile ilişkilendirilecek
        //public AppUser AppUser { get; set; } // Navigasyon özelliği



        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
