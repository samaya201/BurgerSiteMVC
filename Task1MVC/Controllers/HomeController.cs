using Microsoft.AspNetCore.Mvc;

namespace Task1MVC.Controllers
{
    public class HomeController : Controller
    {



        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Menu()
        {
            return View();
        }

        public IActionResult Book()
        {
            return View();
        }
    }
}
