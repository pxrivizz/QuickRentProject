using Microsoft.AspNetCore.Mvc;
using QuickRentProject.Data;
using QuickRentProject.Models.Entities;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class GirisController : Controller
    {
        // Database Bağlantısı Burda Yapıldı!!!!.
        private readonly QuickRentDbContext context;
        public GirisController(QuickRentDbContext _context) {
            context = _context;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KayitOl(RegisterViewModel model)
        {
            var kullaniciVarMi = context.Kullanicilars.FirstOrDefault(p => p.Eposta == model.eposta);

            if (kullaniciVarMi != null)
            {
                ModelState.AddModelError("", "Bu E-posta: " + model.eposta + " kullanımda.");
            }
            else
            {
                var yeniKullanici = new Kullanicilar
                {
                    Ad = model.ad,
                    Soyad = model.soyad,
                    Eposta = model.eposta,
                    Sifre = model.sifre,
                    Telefon = model.telefon,
                    Rol = "Musteri",
                    OlusturmaTarihi = DateTime.Now
                };

                context.Kullanicilars.Add(yeniKullanici);
                context.SaveChanges();
                return View("Login");
            }
            return View(model);
        }


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var kullanici = context.Kullanicilars.FirstOrDefault(p => p.Eposta == model.eposta && p.Sifre == model.sifre);
            
            if (kullanici != null)
            {
                if(kullanici.Rol == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if(kullanici.Rol == "Musteri")
                {
                    return RedirectToAction("Index", "Musteri");
                }
                else if (kullanici.Rol == "Calisan")
                {
                    return RedirectToAction("Anasayfa","Araba");
                }
            }
            else
            {
                ModelState.AddModelError("", model.eposta + " Kullanıcı Bulunamadı");
                return View(model);
            }
                return View(model);
        }
      

       

    }
}
