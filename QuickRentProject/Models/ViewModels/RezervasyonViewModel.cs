using QuickRentProject.Models.Entities;
using System.ComponentModel.DataAnnotations;

public class RezervasyonViewModel
{
    public Arabalar Araba { get; set; }
    public int ArabaFkId { get; set; }

    [Required(ErrorMessage = "Alış tarihi zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime KiralamaTarihi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "İade tarihi zorunludur.")]
    [DataType(DataType.Date)]
    public DateTime TeslimTarihi { get; set; } = DateTime.Today.AddDays(3);

    public decimal ToplamTutar { get; set; }
}