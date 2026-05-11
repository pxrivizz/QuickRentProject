using System;
using System.Collections.Generic;

namespace QuickRentProject.Models.Entities;

public partial class Kullanicilar
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string Eposta { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public string? Telefon { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? OlusturmaTarihi { get; set; }

    public DateTime? SonGirisTarihi { get; set; }

    public virtual Cezalar? Cezalar { get; set; }

    public virtual ICollection<Kiralamalar> KiralamalarMusteris { get; set; } = new List<Kiralamalar>();

    public virtual ICollection<Kiralamalar> KiralamalarCalisans { get; set; } = new List<Kiralamalar>();

    public virtual ICollection<Loglar> Loglars { get; set; } = new List<Loglar>();
}
