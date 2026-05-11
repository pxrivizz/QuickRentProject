using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Loglar
{
    public int Id { get; set; }

    public string Konu { get; set; } = null!;

    public string Oncelik { get; set; } = null!;

    public string Kategori { get; set; } = null!;

    public string? Aciklama { get; set; }

    public int? OlusturanId { get; set; }

    public DateTime OlusturmaTarihi { get; set; }

    public virtual Kullanicilar? Olusturan { get; set; }
}
