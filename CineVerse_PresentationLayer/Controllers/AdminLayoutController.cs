using Microsoft.AspNetCore.Mvc;

namespace CineVerse_PresentationLayer.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
