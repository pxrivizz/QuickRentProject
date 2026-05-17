using QuickRentProject.Models.Entities;

namespace QuickRentProject.Models.ViewModels
{
    public class RaporViewModel
    {
        // ── Kiralama istatistikleri ──────────────
        public decimal ToplamGelir { get; set; }
        public int ToplamKiralama { get; set; }
        public int AktifKiralama { get; set; }
        public int TamamlananKiralama { get; set; }

        // Aylık gelir (son 6 ay) → grafik için
        public List<AylikGelir> AylikGelirler { get; set; } = new();

        // ── Araç kullanım oranları ───────────────
        public int ToplamArac { get; set; }
        public int MusaitArac { get; set; }
        public int KiradaArac { get; set; }
        public int BakimdaArac { get; set; }

        // ── Müşteri aktivitesi ───────────────────
        public List<MusteriAktivite> TopMusteriler { get; set; } = new();

        // ── Ceza / hasar kayıtları ───────────────
        public List<Cezalar> SonCezalar { get; set; } = new();
        public decimal ToplamCezaTutari { get; set; }
        public int ToplamCezaSayisi { get; set; }
    }

    public class AylikGelir
    {
        public string Ay { get; set; } = "";
        public decimal Gelir { get; set; }
        public int KiralamaSayisi { get; set; }
    }

    public class MusteriAktivite
    {
        public string AdSoyad { get; set; } = "";
        public string Eposta { get; set; } = "";
        public int KiralamaSayisi { get; set; }
        public decimal ToplamHarcama { get; set; }
    }
}