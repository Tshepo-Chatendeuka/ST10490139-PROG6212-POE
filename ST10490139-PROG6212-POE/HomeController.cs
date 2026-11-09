using Microsoft.AspNetCore.Mvc;

namespace RaceDay.APIx
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
