using CineVerse.BussinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse_PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminMovieController : Controller
    {
        private readonly IMovieService _movieService;

        public AdminMovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public IActionResult MovieList()
        {
            var values = _movieService.TGetAll();
            return View(values);
        }
    }
}
