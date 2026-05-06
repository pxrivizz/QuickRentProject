using QuickRentProject.Models.Entities;

namespace QuickRentProject.Models.ViewModels
{
    public class ArabaViewModel
    {
        public List<Entities.Arabalar> arabalars { get; set; }
        public Arabalar gelenAraba { get; set; } // Düzenleme sayfasına gondermek icin bir tane araba oluşturduk.
        public Arabalar eklenecekAraba { get; set; } // Ekleme sayfasına gondermek icin bir tane araba oluşturduk.
        public string? ArabaFotoYolu { get; set; }

    }
}
