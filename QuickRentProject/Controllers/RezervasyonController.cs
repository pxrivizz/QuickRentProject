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
            return View("Listele",gidenVeri);
        }

        [HttpPost]
        public IActionResult RezervasyonOlustur(RezervasyonViewModel model)
        {
            var kiralanacakAraba = context.Arabalars.FirstOrDefault(p => p.Id == model.ArabaFkId);
            if (kiralanacakAraba != null)
            {
                var kiralama = new Kiralamalar
                {
                    MusteriFkId = int.Parse(HttpContext.Session.GetString("KullaniciId")),
                    ArabaFkId = model.ArabaFkId,
                    KiralamaTarihi = model.KiralamaTarihi,
                    TeslimTarihi = model.TeslimTarihi,
                    ToplamTutar = model.ToplamTutar,
                    Durum = "Onay Bekliyor"
                };
                kiralanacakAraba.Durum = "Kirada";
                context.Kiralamalars.Add(kiralama);
                context.SaveChanges();
                return RedirectToAction("Anasayfa", "Musteri");
            }
            return View(model);

        }
        [HttpGet]
        public IActionResult Onayla(int Id)
        {
            if (Id > 0)
            {
                var onaylananRez = context.Kiralamalars.FirstOrDefault(p => p.Id == Id);
                onaylananRez.Durum = "Aktif";
                context.SaveChanges();
                TempData["Basari"] = "Rezervasyon başarıyla onaylandı.";

            }
            return RedirectToAction("Listele");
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
        [HttpGet]
        public IActionResult Ekle(int kiralamaId)
        {
            var kiralama = context.Kiralamalars
                .Include(k => k.ArabaFk)
                .FirstOrDefault(k => k.Id == kiralamaId);

            var ceza = new Cezalar
            {
                KiralamaFkId = kiralamaId,
                KiralamaFk = kiralama      
            };

            return View(ceza);
        }
    }
}