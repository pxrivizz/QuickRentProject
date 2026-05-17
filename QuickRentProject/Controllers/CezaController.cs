using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuickRentProject.Data;
using QuickRentProject.Models.Entities;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class CezaController : Controller
    {
        private readonly QuickRentDbContext context;
        public CezaController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Ekle(int id)
        {
            var kiralama = context.Kiralamalars
                .Include(k => k.ArabaFk)
                .Include(k => k.MusteriFk)
                .FirstOrDefault(k => k.Id == id);

            if (kiralama == null)
            {
                return NotFound();
            }
            else
            {
                var model = new CezaViewModel
                {
                    Id = kiralama.Id,
                    KiralamaFkId = kiralama.Id,
                    ArabaFk = kiralama.ArabaFk,
                    MusteriFk = kiralama.MusteriFk,
                    KiralamaBilgisi = kiralama
                };

                return View(model);
            }
        }
        [HttpPost]
        public IActionResult Ekle(int id, CezaViewModel model)
        {
            var kiralamaBul = context.Kiralamalars.Include(k => k.ArabaFk).Include(k => k.MusteriFk).FirstOrDefault(k => k.Id == id);
            if (kiralamaBul != null)
            {
                if (model.HasarMevcut == false)
                {
                    TempData["Hata"] = "Hasar mevcut değil. Ceza Oluşturulamadı.";
                    return RedirectToAction("Listele", "Rezervasyon");
                }
                else
                {
                    var ceza = new Cezalar
                    {
                        KiralamaFkId = model.KiralamaFkId,
                        HasarMevcut = model.HasarMevcut,
                        CezaTutari = model.CezaTutari,
                        HasarAciklama = model.HasarAciklama,
                        OlusturanCalisanFkId = int.Parse(HttpContext.Session.GetString("KullaniciId")),
                        OlusturmaTarihi = DateTime.Now
                    };
                    if (!ceza.HasarAciklama.IsNullOrEmpty()){

                        context.Cezalars.Add(ceza);
                        context.SaveChanges();
                        TempData["Basari"] = "Ceza başarıyla oluşturuldu.";
                        return RedirectToAction("Listele", "Rezervasyon");
                    }
                    else
                    {
                        TempData["Hata"] = "Açıklama boş bırakılamaz.";
                        return View(model);
                    }
                   
                }
            }
            return NotFound();
        }
    }
}