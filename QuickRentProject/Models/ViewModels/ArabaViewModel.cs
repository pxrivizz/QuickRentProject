using QuickRentProject.Models.Entities;

namespace QuickRentProject.Models.ViewModels
{
    public class ArabaViewModel
    {
        public List<Entities.Arabalar> arabalars {  get; set; }
        public Arabalar gelenAraba = new Arabalar(); // Düzenleme sayfasına gondermek icin bir tane araba oluşturduk.

    }
}
