using GIT.TransactionIdempotency.DL.Models;
using System.Net.Http.Json;
using System.Net;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using GIT.TransactionIdempotency.BL.ServiceInterfaces;

namespace IntegrationTests.Tests
{
    public class WeatherForecastControllerTests
    {
        private readonly HttpClient _client;
        private readonly IWeatherForecastService _weatherForecastService;
        private static readonly string baseURL = "/api/WeatherForecast";

        public WeatherForecastControllerTests()
        {
            var appFactory = new ApplicationFactory();
            _weatherForecastService = Substitute.For<IWeatherForecastService>();
            _client = appFactory.CreateClient();
        }

        [Fact]
        public async Task GetRandomWeatherForecast_ReturnsMockedData()
        {
            var response = await _client.GetAsync(baseURL);

            response.EnsureSuccessStatusCode();
            var forecasts = await response.Content.ReadFromJsonAsync<List<WeatherForecast>>();

            Assert.Equal(response.StatusCode, HttpStatusCode.OK);
            Assert.NotEmpty(forecasts);
        }
    }
}