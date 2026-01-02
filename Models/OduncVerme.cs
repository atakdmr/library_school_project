namespace KutuphaneOtomasyon.Models
{
    public class OduncVerme
    {
        public int Id { get; set; }
        public int UyeId { get; set; }
        public int KitapId { get; set; }
        public string OduncAlmaTarihi { get; set; } = string.Empty;
        public string? IadeTarihi { get; set; }
        public string Durum { get; set; } = "OduncAlindi";
        public string? UyeAdi { get; set; }
        public string? KitapBaslik { get; set; }
    }
}

