using System.ComponentModel.DataAnnotations;
using QuickRentProject.Models.Entities;

namespace QuickRentProject.Models.ViewModels
{
    public class CezaViewModel
    {
        public int KiralamaId { get; set; }

        public Kiralamalar? Kiralama { get; set; }

        public bool HasarMevcut { get; set; }

        [Range(0, 999999, ErrorMessage = "Geçerli bir tutar girin.")]
        public decimal CezaTutari { get; set; }

        [StringLength(150)]
        public string? HasarAciklama { get; set; }
    }
}