using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Islemler
{
    public int Id { get; set; }

    public int KiralamaFkId { get; set; }

    public string? IslemKodu { get; set; } = null!;

    public decimal Tutar { get; set; }

    public string Durum { get; set; } = null!;

    public DateTime IslemTarihi { get; set; }

    public virtual Kiralamalar KiralamaFk { get; set; } = null!;
}
