using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.Helpers.Constants;
using IntegrationTests.Mocks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;


namespace IntegrationTests
{
    internal class ApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Connection string se čita eagerly tokom registracije servisa u Program.cs (DbContext +
            // health check), prije nego WebApplicationFactory primijeni ConfigureAppConfiguration.
            // Zato ga postavljamo kao environment varijablu ovdje, prije pokretanja Program.Main —
            // WebApplication.CreateBuilder učitava env varijable kao bazni config izvor.
            // Stvarna konekcija se ne otvara jer test ne gađa bazu niti /health endpoint.
            Environment.SetEnvironmentVariable(
                $"ConnectionStrings__{DBName.TRANIDEMPOTENCY}",
                "Host=localhost;Database=test;Username=test;Password=test");

            builder.ConfigureServices(services =>
            {
                var mockService = Substitute.For<IWeatherForecastService>();

                // Mock each service method
                mockService.GetRandomWeatherForecast().Returns(WeatherForecastMock.MockedForecast);

                services.AddSingleton(mockService);
            });
        }
    }
}
