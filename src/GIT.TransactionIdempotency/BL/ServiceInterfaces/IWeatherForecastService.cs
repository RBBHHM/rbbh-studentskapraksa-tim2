using GIT.TransactionIdempotency.DL.Models;
using GIT.TransactionIdempotency.Exceptions.Validations;

namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    public interface IWeatherForecastService
    {
        /// <summary>
        /// Retrieves random weather forecast.
        /// </summary>
        /// <returns>IEnumerable WeatherForecast</returns>
        IEnumerable<WeatherForecast> GetRandomWeatherForecast();

        /// <summary>
        /// Retrieves random weather forecast
        /// </summary>
        /// <param name="forecast">forecast</param>
        /// <returns>WeatherForecast</returns>
        Result<WeatherForecast> GetRandomWeatherForecast(string forecast);
    }
}
