namespace KutuphaneOtomasyon.Models
{
    public class Uye
    {
        public int Id { get; set; }
        public string? TCKimlik { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? Adres { get; set; }
        public string? KayitTarihi { get; set; }
        public string Durum { get; set; } = "Aktif";
    }
}

