using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PhotoAlbum_Bacocanag.Models;

namespace PhotoAlbum_Bacocanag.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Arts()
        {             
            return View();
        }

        public IActionResult Cats()
        {
            return View();
        }

        public IActionResult Miata()
        {
            return View();
        }

        public IActionResult Japan()
        {
            return View();
        }
        public IActionResult Anime()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
