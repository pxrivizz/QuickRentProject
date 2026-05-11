using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Kiralamalar
{
    public int ArabaFkId { get; set; }

    public int MusteriFkId { get; set; }

    public int? OnaylayanCalisanFkId { get; set; }

    public DateTime? KiralamaTarihi { get; set; }

    public DateTime? TeslimTarihi { get; set; }

    public decimal ToplamTutar { get; set; }

    public string? Durum { get; set; }

    public int Id { get; set; }

    public virtual Arabalar ArabaFk { get; set; } = null!;

    public virtual ICollection<Cezalar> Cezalars { get; set; } = new List<Cezalar>();

    public virtual ICollection<Islemler> Islemlers { get; set; } = new List<Islemler>();

    public virtual Kullanicilar MusteriFk { get; set; } = null!;

    public virtual Kullanicilar? OnaylayanCalisanFk { get; set; }
}
