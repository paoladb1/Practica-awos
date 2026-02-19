using Microsoft.AspNetCore.Mvc;
using Practica_awos.Services;

namespace Practica_awos.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieServices _movieServices;

        public MoviesController(MovieServices movieServices)
        {
            _movieServices = movieServices;
        }

        //get:movies
        public async Task<IActionResult> Index()
        {
            var movies = await _movieServices.GetPopularMovies();
            return View(movies);
        }
    }
}
