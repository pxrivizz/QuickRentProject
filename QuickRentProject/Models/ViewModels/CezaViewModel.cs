namespace QuickRentProject.Models.ViewModels
{
    public class CezaViewModel
    {
        public int Id { get; set; }
        public int KiralamaFkId { get; set; }
        public Entities.Kiralamalar? KiralamaBilgisi { get; set; }
        public Entities.Arabalar? ArabaFk { get; set; }
        public Entities.Kullanicilar? MusteriFk { get; set; }

        public bool HasarMevcut { get; set; }
        public decimal CezaTutari { get; set; }
        public string? HasarAciklama { get; set; }
    }
}