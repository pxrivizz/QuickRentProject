using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using QuickRentProject.Data;
using QuickRentProject.Models.Entities;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class ArabaController : Controller
    {
        public readonly QuickRentDbContext context;
        public ArabaController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Anasayfa()
        {

            var gidenVeri = new AnasayfaViewModel
            {
                // KullaniciRolu = HttpContext.Session.GetString("KullaniciRolu"), #bunu view içinde yap burda kötü.
                arabalars = context.Arabalars.Include(a => a.Kiralamalars).ToList()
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

            if (id == null)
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
                    SonDegisiklik = DateTime.Now,
                    VitesTuru = model.gelenAraba.VitesTuru,
                    FotoUrl = model.gelenAraba.FotoUrl
                };
                if(eklenecekAraba != null)
                {
                    context.Arabalars.Add(eklenecekAraba);
                    context.SaveChanges();
                    TempData["Basari"] = "Yeni araç başarıyla eklendi.";
                    return RedirectToAction("Anasayfa", "Calisan");
                }
                else
                {
                    TempData["Hata"] = "Gerekli yerler boş bırakılamaz.";
                    return View(model);
                }

            }

            // model.arabalars = context.Arabalars.ToList();
            return View("Duzenle", model);
        }

        [HttpPost]
        public IActionResult Duzenle(int id, ArabaViewModel model, IFormFile? Fotograf)
        {
            var guncellenecekAraba = context.Arabalars.FirstOrDefault(p => p.Id == id);
            if (guncellenecekAraba != null && model.gelenAraba != null)
            {
                guncellenecekAraba.Marka = model.gelenAraba.Marka;
                guncellenecekAraba.Model = model.gelenAraba.Model;
                guncellenecekAraba.Plaka = model.gelenAraba.Plaka;
                guncellenecekAraba.Yil = model.gelenAraba.Yil;
                guncellenecekAraba.Tip = model.gelenAraba.Tip;
                guncellenecekAraba.GunlukFiyat = model.gelenAraba.GunlukFiyat;
                guncellenecekAraba.Durum = model.gelenAraba.Durum;
                guncellenecekAraba.Kilometre = model.gelenAraba.Kilometre;
                guncellenecekAraba.Aciklama = model.gelenAraba.Aciklama;
                guncellenecekAraba.SonDegisiklik = DateTime.Now;
                guncellenecekAraba.VitesTuru = model.gelenAraba.VitesTuru;

                if (Fotograf != null && Fotograf.Length > 0)
                {
                    var dosyaUzantisi = Path.GetExtension(Fotograf.FileName);
                    var rasgeleDosyaAdi = Guid.NewGuid().ToString() + dosyaUzantisi;
                    var dosyaYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/Arabalar", rasgeleDosyaAdi);

                    var dizinYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/Arabalar");
                    if (!Directory.Exists(dizinYolu))
                    {
                        Directory.CreateDirectory(dizinYolu);
                    }

                    using (var stream = new FileStream(dosyaYolu, FileMode.Create))
                    {
                        Fotograf.CopyTo(stream);
                    }

                    guncellenecekAraba.FotoUrl = "/images/Arabalar/" + rasgeleDosyaAdi;
                }

                context.SaveChanges();
                TempData["Basari"] = "Araç bilgileri başarıyla güncellendi.";
                return RedirectToAction("Anasayfa", "Calisan");
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult AraciSil(int id)
        {
            var silinecekAraba = context.Arabalars.FirstOrDefault(p => p.Id == id);
            if (silinecekAraba != null)
            {
                var rezVarMi = context.Kiralamalars.FirstOrDefault(p => p.Id == id);
                if(rezVarMi != null)
                {
                    TempData["Hata"] = "Bu araç şu anda kiralanmış durumda, silinemez.";
                    return RedirectToAction("Anasayfa","Calisan");
                }
                else
                {
                    context.Arabalars.Remove(silinecekAraba);
                    context.SaveChanges();
                    TempData["Basari"] = silinecekAraba.Marka + " " + silinecekAraba.Model + " başarıyla silindi.";
                    return RedirectToAction("Anasayfa", "Calisan");
                }
            }
            else
            {
                ModelState.AddModelError("", "Bu id'ye sahip bir araba bulunamadı: " + id);
            }
            return RedirectToAction("Anasayfa", "Calisan");
        }

    }
}
