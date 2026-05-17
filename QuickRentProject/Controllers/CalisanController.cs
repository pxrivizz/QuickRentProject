using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
                arabalars = context.Arabalars.Include(p => p.Kiralamalars).ToList()
            };
            return View("Anasayfa", gidenVeri);

        }
    }
}