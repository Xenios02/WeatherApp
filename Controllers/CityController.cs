using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;

namespace WeatherApp.Controllers
{
    public class CityController : Controller
    {

        [Route("weather/{cityCode}")]
        public IActionResult Details(string cityCode)
        {
            var cityWeatherList = new CityWeatherListClass();

            var cityWeather = cityWeatherList.List.Where(city => city.CityUniqueCode == cityCode).FirstOrDefault();

            return View(cityWeather);
        }
    }
}
