using QuickRentProject.Models.Entities;

namespace QuickRentProject.Models.ViewModels
{
    public class RezervasyonViewModel
    {
        public List<Entities.Kullanicilar> Musteriler { get; set; }
        public Arabalar? Araba { get; set; }  
        public int MusteriFkId { get; set; }
        public int ArabaFkId { get; set; }
        public DateTime KiralamaTarihi { get; set; }
        public DateTime TeslimTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
    }
}