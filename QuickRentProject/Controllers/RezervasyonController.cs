using Microsoft.AspNetCore.Mvc;

namespace QuickRentProject.Controllers
{
    public class RezervasyonController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
