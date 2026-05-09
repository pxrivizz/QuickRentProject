using Microsoft.AspNetCore.Mvc;
using QuickRentProject.Data;
using QuickRentProject.Models.Entities;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class CalisanController : Controller
    {
        private readonly QuickRentDbContext context;
        public CalisanController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Anasayfa()
        {
            var gidenVeri = new AnasayfaViewModel
            {
                KullaniciRolu = "Calisan", // Test amacli veri yaptım asıl seyi session ile yapıcam.
                arabalars = context.Arabalars.ToList()
            };
            return View(gidenVeri);
        }

       

        [HttpGet]
        public IActionResult Duzenle(int? id)
        {
            var gidenVeri = new ArabaViewModel
            {
                arabalars = context.Arabalars.ToList()
            };
            
            if(id == null)
            {
                gidenVeri.gelenAraba = new Arabalar();
                return View(gidenVeri);
            }
            else
            {
                var arac = context.Arabalars.FirstOrDefault(a => a.Id == id);
                if (arac == null) return NotFound();
                gidenVeri.gelenAraba = arac;
            }
            return View(gidenVeri);
        }


        [HttpPost]
        public IActionResult ArabaEkle(ArabaViewModel model)
        {
            if (model.gelenAraba != null)
            {
                var eklenecekAraba = new Arabalar
                {
                    Marka = model.gelenAraba.Marka,
                    Model = model.gelenAraba.Model,
                    Plaka = model.gelenAraba.Plaka,
                    Yil = model.gelenAraba.Yil,
                    Tip = model.gelenAraba.Tip,
                    GunlukFiyat = model.gelenAraba.GunlukFiyat,
                    Durum = model.gelenAraba.Durum,
                    Kilometre = model.gelenAraba.Kilometre,
                    Aciklama = model.gelenAraba.Aciklama,
                    OlusturmaTarihi = DateTime.Now,
                    SonDegisiklik = DateTime.Now
                };

                context.Arabalars.Add(eklenecekAraba);
                context.SaveChanges();

                TempData["Basari"] = $"{eklenecekAraba.Marka} {eklenecekAraba.Model} eklendi.";
                return RedirectToAction("Anasayfa");
            }

            model.arabalars = context.Arabalars.ToList();
            return View("Duzenle", model);
        }

        [HttpPost]
        public IActionResult AraciSil(int id)
        {
            var silinecekAraba = context.Arabalars.FirstOrDefault(p => p.Id == id);
            if (silinecekAraba != null)
            {
                context.Arabalars.Remove(silinecekAraba);
                context.SaveChanges();
                return RedirectToAction("Anasayfa");
            }
            else
            {
                ModelState.AddModelError("", "Bu id'ye sahip bir araba bulunamadı: " + id);
            }
            return RedirectToAction("Anasayfa");
        }
    }
}