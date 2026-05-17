using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickRentProject.Data;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly QuickRentDbContext context;

        public AdminController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Anasayfa()
        {
            var bugun = DateTime.Now;
            var altiAyOnce = bugun.AddMonths(-6);

            var tumKiralamalars = context.Kiralamalars
                .Include(k => k.MusteriFk)
                .Include(k => k.ArabaFk)
                .ToList();

            var tamamlanan = tumKiralamalars
                .Where(k => k.Durum == "Tamamlandi")
                .ToList();

            var aylikGelirler = Enumerable.Range(0, 6)
                .Select(i =>
                {
                    var ay = bugun.AddMonths(-i);
                    var ayKiralamalars = tamamlanan
                        .Where(k => k.KiralamaTarihi.HasValue
                                 && k.KiralamaTarihi.Value.Year == ay.Year
                                 && k.KiralamaTarihi.Value.Month == ay.Month)
                        .ToList();

                    return new AylikGelir
                    {
                        Ay = ay.ToString("MMM yyyy"),
                        Gelir = ayKiralamalars.Sum(k => k.ToplamTutar),
                        KiralamaSayisi = ayKiralamalars.Count
                    };
                })
                .OrderBy(a => a.Ay)
                .ToList();

            var tumAraclar = context.Arabalars.ToList();

            var topMusteriler = tumKiralamalars
                .Where(k => k.MusteriFk != null)
                .GroupBy(k => k.MusteriFkId)
                .Select(g => new MusteriAktivite
                {
                    AdSoyad = g.First().MusteriFk.Ad + " " + g.First().MusteriFk.Soyad,
                    Eposta = g.First().MusteriFk.Eposta,
                    KiralamaSayisi = g.Count(),
                    ToplamHarcama = g.Sum(k => k.ToplamTutar)
                })
                .OrderByDescending(m => m.KiralamaSayisi)
                .Take(8)
                .ToList();

            var cezalar = context.Cezalars
                .Include(c => c.KiralamaFk)
                    .ThenInclude(k => k!.MusteriFk)
                .Include(c => c.KiralamaFk)
                    .ThenInclude(k => k!.ArabaFk)
                .Where(c => c.HasarMevcut == true)
                .OrderByDescending(c => c.OlusturmaTarihi)
                .Take(10)
                .ToList();

            var model = new RaporViewModel
            {

                ToplamGelir = tamamlanan.Sum(k => k.ToplamTutar),
                ToplamKiralama = tumKiralamalars.Count,
                AktifKiralama = tumKiralamalars.Count(k => k.Durum == "Aktif"),
                TamamlananKiralama = tamamlanan.Count,

                AylikGelirler = aylikGelirler,

                ToplamArac = tumAraclar.Count,
                MusaitArac = tumAraclar.Count(a => a.Durum == "Müsait"),
                KiradaArac = tumAraclar.Count(a => a.Durum == "Kirada"),
                BakimdaArac = tumAraclar.Count(a => a.Durum == "Bakımda"),

                TopMusteriler = topMusteriler,

                SonCezalar = cezalar,
                ToplamCezaTutari = cezalar.Sum(c => c.CezaTutari ?? 0),
                ToplamCezaSayisi = cezalar.Count
            };

            return View(model);
        }
    }
}