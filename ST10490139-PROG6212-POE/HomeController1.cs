using Microsoft.AspNetCore.Mvc;

namespace RaceDay.APIx
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
