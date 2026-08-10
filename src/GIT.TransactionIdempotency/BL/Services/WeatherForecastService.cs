using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.Services
{
    public class WeatherForecastService(IHttpClientFactory _httpClientFactory, ILogger<WeatherForecast> _logger) : IWeatherForecastService
    {
        private static readonly string[] _summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        public IEnumerable<WeatherForecast> GetRandomWeatherForecast()
        {
            var result = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = _summaries[Random.Shared.Next(_summaries.Length)]
            })
            .ToArray();

            return result;
        }

        public Result<WeatherForecast> GetRandomWeatherForecast(string forecast)
        {
            if (string.IsNullOrWhiteSpace(forecast))
            {
                return Result<WeatherForecast>.ValidationError("Invalid forecast used!", nameof(forecast));
            }

            if (!forecast.All(char.IsLetter))
            {
                return Result<WeatherForecast>.ValidationError("Only letters allowed!", nameof(forecast));
            }

            var isValidForecast = _summaries.Any(x => x.Equals(forecast, StringComparison.OrdinalIgnoreCase));

            if (!isValidForecast)
            {
                return Result<WeatherForecast>.NotFoundError("Forecast not found!", nameof(forecast));
            }

            var weather = new WeatherForecast
            {
                Date = DateOnly.FromDayNumber(100),
                Summary = forecast,
                TemperatureC = 100
            };

            return Result<WeatherForecast>.Success(weather);
        }
    }

}
