using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuickRentProject.Models.Entities;

public partial class Kiralamalar
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int ArabaFkId { get; set; }
    public int MusteriFkId { get; set; }
    public int? OnaylayanCalisanFkId { get; set; }
    public DateTime? KiralamaTarihi { get; set; }
    public DateTime? TeslimTarihi { get; set; }
    public decimal ToplamTutar { get; set; }
    public string? Durum { get; set; }

    public virtual Arabalar ArabaFk { get; set; } = null!;
    public virtual Kullanicilar? OnaylayanCalisanFk { get; set; }
    public virtual Kullanicilar? MusteriFk { get; set; } 
}