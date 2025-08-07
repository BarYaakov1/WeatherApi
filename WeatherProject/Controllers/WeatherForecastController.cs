using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using WeatherApiApp.Models;

namespace WeatherApiApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public WeatherController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentWeather([FromQuery] string city = "London")
        {
            var apiKey = "39f8ecaf506c4f76b3f55139222906";
            var url = $"https://api.weatherapi.com/v1/forecast.json?key={apiKey}&q={city}&days=1&aqi=yes&alerts=yes";

            var response = await _httpClient.GetStringAsync(url);
            var weather = JsonConvert.DeserializeObject<WeatherResponse>(response);

            return Ok($"the weather in {city} is: temp{weather.Current.TempC} condition {weather.Current.Condition.Text}");
        }

        [HttpGet("forecast")]
        public async Task<IActionResult> GetForecast([FromQuery] string city = "London", [FromQuery] int days = 3)
        {
            var apiKey = "39f8ecaf506c4f76b3f55139222906";
            var url = $"https://api.weatherapi.com/v1/forecast.json?key={apiKey}&q={city}&days={days}&aqi=yes&alerts=yes";

            var response = await _httpClient.GetStringAsync(url);
            var json = JsonConvert.DeserializeObject<object>(response); 

            return Ok(json);
        }
    }
}