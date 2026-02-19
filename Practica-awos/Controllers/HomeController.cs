using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Practica_awos.Models;
using Practica_awos.Services;

namespace Practica_awos.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieServices _movieServices;

        public HomeController(MovieServices movieServices)
        {
           _movieServices = movieServices;
        }
        public async Task<IActionResult> Index()
        {
            var movies = await _movieServices.GetPopularMovies();
            return Json(movies);
        }

        

    }
}
