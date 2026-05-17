using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickRentProject.Data;
using QuickRentProject.Models.Entities;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class RezervasyonController : Controller
    {
        private readonly QuickRentDbContext context;

        public RezervasyonController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult RezervasyonOlustur(int arabaId)
        {
            var araba = context.Arabalars.FirstOrDefault(a => a.Id == arabaId);
            var model = new RezervasyonViewModel
            {
                Musteriler = context.Kullanicilars.ToList(),
                ArabaFkId = arabaId,
                Araba = araba,
                KiralamaTarihi = DateTime.Today,
                TeslimTarihi = DateTime.Today.AddDays(3)
            };

            return View("Olustur", model);
        }
        [HttpGet]
        public IActionResult Listele()
        {
            var gidenVeri = new KiralamaListeleViewModel
            {
                Kiralamalars = context.Kiralamalars
                    .Include(k => k.ArabaFk)
                    .Include(k => k.MusteriFk)
                    .ToList()
            };
            return View("Listele", gidenVeri);
        }

        [HttpPost]
        public IActionResult RezervasyonOlustur(RezervasyonViewModel model )
        {
            var kiralanacakAraba = context.Arabalars.FirstOrDefault(p => p.Id == model.ArabaFkId);
            int kiraYapacakMusteriFkId = 0;
            if (kiralanacakAraba != null)
            {
                if (HttpContext.Session.GetString("KullaniciRol") == "Calisan" || HttpContext.Session.GetString("KullaniciRol") == "Admin")
                {
                    kiraYapacakMusteriFkId = model.MusteriFkId;
                }
                else
                {
                    kiraYapacakMusteriFkId = int.Parse(HttpContext.Session.GetString("KullaniciId"));
                }
                var kiralama = new Kiralamalar
                {
                    MusteriFkId = kiraYapacakMusteriFkId,
                    ArabaFkId = model.ArabaFkId,
                    KiralamaTarihi = model.KiralamaTarihi,
                    TeslimTarihi = model.TeslimTarihi,
                    ToplamTutar = model.ToplamTutar,
                    Durum = "Onay Bekliyor",
                    OnaylayanCalisanFkId = 0,
                };
                kiralanacakAraba.Durum = "Kirada";
                context.Kiralamalars.Add(kiralama);
                context.SaveChanges();
                TempData["Basari"] = "Rezervasyon talebiniz başarıyla alındı.";
                return RedirectToAction("Anasayfa", "Musteri");

            }

            return View(model);

        }
        [HttpPost]
        public IActionResult Onayla(int Id)
        {
            if (Id > 0)
            {
                var onaylananRez = context.Kiralamalars.FirstOrDefault(p => p.Id == Id);
                onaylananRez.Durum = "Aktif";
                context.SaveChanges();
                TempData["Basari"] = "Rezervasyon başarıyla onaylandı.";
                return RedirectToAction("Listele", "Rezervasyon");

            }
            return RedirectToAction("Listele", "Rezervasyon");
        }
        [HttpPost]
        public IActionResult Iptal(int Id)
        {
            if (Id > 0)
            {
                var iptalRez = context.Kiralamalars.FirstOrDefault(p => p.Id == Id);

                if (iptalRez != null)
                {
                    var durumGuncellenecekAraba = context.Arabalars.FirstOrDefault(p => p.Id == iptalRez.ArabaFkId);

                    if (durumGuncellenecekAraba != null)
                    {
                        iptalRez.Durum = "İptal Edildi";
                        durumGuncellenecekAraba.Durum = "Müsait";

                        context.SaveChanges();
                        TempData["Basari"] = "Rezervasyon başarıyla iptal edildi.";
                        return RedirectToAction("Listele");
                    }
                }
            }
            return RedirectToAction("Listele");
        }
        [HttpPost]
        public IActionResult Iade(int id)
        {
            var kiralama = context.Kiralamalars
                .Include(k => k.ArabaFk)
                .Include(k => k.MusteriFk)
                .FirstOrDefault(k => k.Id == id);

            if (kiralama == null)
            {
                return NotFound();
            }

            return View(kiralama);

        }
        [HttpPost]
        public IActionResult IadeAl(int id)
        {
            var KiralamaIade = context.Kiralamalars
                            .Include(k => k.ArabaFk)
                          .FirstOrDefault(k => k.Id == id);

            if (KiralamaIade != null)
            {
                KiralamaIade.Durum = "Tamamlandi";
                KiralamaIade.ArabaFk.Durum = "Müsait";
                context.SaveChanges();

            }
            return RedirectToAction("Anasayfa", "Araba");
        }
    }
}