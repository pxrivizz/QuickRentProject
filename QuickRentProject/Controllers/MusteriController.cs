using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuickRentProject.Data;
using QuickRentProject.Models;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class MusteriController : Controller
    {
        private readonly QuickRentDbContext context;

        public MusteriController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Anasayfa(string tip, string durum, string arama)
        {

            var aracListesi = context.Arabalars
                .Where(x => (string.IsNullOrEmpty(tip) || x.Tip == tip) &&
                            (string.IsNullOrEmpty(durum) || x.Durum == durum) &&
                            (string.IsNullOrEmpty(arama) || x.Marka.Contains(arama)))
                .ToList();

            var gidecekVeri = new MusteriViewModel
            {
                Arabalar = aracListesi,
                ArabaTur = tip,
                ArabaDurum = durum,
                Arama = arama
            };


            return View(gidecekVeri);
        }
        [HttpGet]
        public IActionResult Listele()
        {
            var musteriListesi = context.Kullanicilars.ToList();
            var gonderilcekListe = new MusteriViewModel
            {
                Musteriler = musteriListesi
            };

            return View(gonderilcekListe);
        }

        
    }
}
