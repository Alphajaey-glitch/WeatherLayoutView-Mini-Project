using Microsoft.AspNetCore.Mvc;

namespace WeatherAppLayoutView.Controllers
{
    public class WeatherController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
