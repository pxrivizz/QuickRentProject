using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;
using QuickRentProject.Data;
using QuickRentProject.Models.ViewModels;

namespace QuickRentProject.Controllers
{
    public class ArabaController : Controller
    {
        private readonly QuickRentDbContext context;
        public ArabaController(QuickRentDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult Anasayfa()
        {
            var gidenVeri = new AnasayfaViewModel
            {
                KullaniciRolu = "Calisan", // Test amacli veri yaptım asıl seyi session ile yapıcam.
                arabalars = context.Arabalars.ToList(),
            };
            return View(gidenVeri);
        }
         

    }
}
