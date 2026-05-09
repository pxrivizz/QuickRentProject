namespace QuickRentProject.Models.ViewModels
{
    public class MusteriViewModel
    {
        public List<Entities.Kullanicilar> Musteriler { get; set; }
        public List<Entities.Arabalar> Arabalar { get; set; }
        public string KullaniciAd { get; set; }
        public string KullaniciSoyad { get; set; }

        public string? ArabaTur { get; set; }
        public string? ArabaDurum { get; set; }
        public string? Arama { get; set; }
    }
}
