using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Cezalar
{
    public int Id { get; set; }

    public int? KiralamaFkId { get; set; }

    public bool? HasarMevcut { get; set; }

    public decimal? CezaTutari { get; set; }

    public string? HasarAciklama { get; set; }

    public int? OlusturanCalisanFkId { get; set; }

    public DateTime? OlusturmaTarihi { get; set; }

    public virtual Kullanicilar IdNavigation { get; set; } = null!;

    public virtual Kiralamalar? KiralamaFk { get; set; }
}
