using GIT.TransactionIdempotency.DL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegrationTests.Mocks
{
    public class WeatherForecastMock
    {
        public static List<WeatherForecast> MockedForecast = new ()
            {
                new () { Date = DateOnly.FromDateTime(DateTime.Now), TemperatureC = 50, Summary = "Seriously Hot" },
                new () { Date = DateOnly.FromDateTime(DateTime.Now), TemperatureC = 0, Summary = "Completely Cold" },
                new () { Date = DateOnly.FromDateTime(DateTime.Now), TemperatureC = 25, Summary = "Pretty Warm" },
            };
    }
}
