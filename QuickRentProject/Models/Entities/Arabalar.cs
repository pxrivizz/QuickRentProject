using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Arabalar
{
    public int Id { get; set; }

    public string Marka { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string Plaka { get; set; } = null!;

    public DateTime Yil { get; set; }

    public string Tip { get; set; } = null!;

    public decimal GunlukFiyat { get; set; }

    public string Durum { get; set; } = null!;

    public int Kilometre { get; set; }

    public string? Aciklama { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public DateTime? SonDegisiklik { get; set; }

    public string? Vin { get; set; }

    public string? FotoUrl { get; set; }
    public string VitesTuru { get; set; }
    public virtual ICollection<Kiralamalar> Kiralamalars { get; set; } = new List<Kiralamalar>();
}
