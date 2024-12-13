namespace Shift_System.Application.DTOs
{
    public class CargoStatusDto
    {
        public string? Status { get; set; } // Örneğin: "Yola Çıktı", "Dağıtımda", "Teslim Edildi"
        public string? Location { get; set; } // Örneğin: "İstanbul Dağıtım Merkezi"
        public DateTime LastUpdated { get; set; } // Son güncellenme zamanı
        public string? Description { get; set; } // Detaylı açıklama
    }
}
