using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using WeatherAppLayoutView.Models;

namespace WeatherAppLayoutView.Controllers
{
    [Controller]
    public class WeatherController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            var weatherData = CityWeather.WeatherData();
            return View(weatherData);
        }
        [Route("/weather/{cityCode}")]
        public IActionResult City(string cityCode)
        {
            var city = CityWeather.WeatherData().Where(city => city.CityUniqueCode == cityCode.ToUpper()).FirstOrDefault();

            return View(city);
        }
    }
}
