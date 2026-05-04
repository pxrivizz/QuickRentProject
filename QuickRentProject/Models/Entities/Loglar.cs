using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Loglar
{
    public int? Id { get; set; }

    public string? Konu { get; set; }

    public string? Oncelik { get; set; }

    public string? Kategori { get; set; }

    public string? Aciklama { get; set; }

    public int? OlusturanId { get; set; }

    public DateTime? OlusturmaTarihi { get; set; }

    public virtual Kullanicilar? Olusturan { get; set; }
}
