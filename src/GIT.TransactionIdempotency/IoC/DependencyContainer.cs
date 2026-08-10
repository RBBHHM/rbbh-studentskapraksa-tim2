//#if (!IsClean)
using GIT.TransactionIdempotency.BL.ServiceInterfaces;
using GIT.TransactionIdempotency.BL.Services;
using GIT.TransactionIdempotency.IoC.Extensions.Authentication;
//#endif
using GIT.TransactionIdempotency.DL.Mapper;
using GIT.TransactionIdempotency.IoC.Extensions.Controllers;
//#if (IsAPI)
using GIT.TransactionIdempotency.IoC.Extensions.CORS;
//#endif
//#if (IsSVC)
using GIT.TransactionIdempotency.IoC.Extensions.Databases;
//#endif   
using GIT.TransactionIdempotency.IoC.Extensions.ExceptionHandling;
using GIT.TransactionIdempotency.IoC.Extensions.Health;
using GIT.TransactionIdempotency.IoC.Extensions.HTTP;
using GIT.TransactionIdempotency.IoC.Extensions.Logging;
using GIT.TransactionIdempotency.IoC.Extensions.Swagger;

namespace GIT.TransactionIdempotency.IoC
{
    public static class DependencyContainer
    {
        /// <summary>
        /// Extends the IServiceCollection to register various services for dependency injection,
        /// including exception handling, health checks, logging, documentation, authentication, databases, and HTTP clients.
        /// Also registers application service classes with their interfaces.
        /// </summary>
        /// <param name="services">The service collection to add services to.</param>
        /// <param name="configuration">The configuration settings for service registration.</param>
        /// <param name="env">Current running environment (e.g. Development, Staging, Production).</param>
        /// <param name="host">Web application host used for Serilog.</param>
        /// <returns>An updated IServiceCollection with registered services.</returns>

        public static IServiceCollection AddServicesExtensions(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment env, IHostBuilder host)
        {
            #region Register builder services for Dependency Injection

            services


                 .AddSingleton(typeof(IAppLoggerService<>), typeof(AppLoggerService<>))

                //#if (IsAPI)
                .AddCORSExtension() // Add CORS for API projects (BFF)
                //#endif
                .AddControllersExtension() // API Controllers
                .AddExceptionHandlingExtension(env) // Global Error Handler
                .AddHealthCheckExtension(configuration) // Health Checks
                .AddSwaggerExtension() // Documentation
                //#if (!IsClean)
                /*.AddAuthenticationExtension(configuration)*/ // Authentication - UNCOMMENT THIS METHOD IF YOU CALL EXTERNAL CLIENTS WITH AUTHENTICATION 
                //#endif
                //#if (IsSVC)
                .AddDatabaseExtension(configuration) // Add DB connections
                //#endif
                .AddHTTPExtension(configuration); // HTTP Clients

            host.AddSerilogExtension(); // Logging

            #endregion

            // Automapper
            MapsterConfiguration.RegisterMappings();

            #region Register application service classes with their interfaces

            //#if (!IsClean)
            services.AddScoped<IWeatherForecastService, WeatherForecastService>();
            services.AddScoped<IAmqService, AmqService>();
            //#if (IsSVC)
            services.AddScoped<ITransactionsService, TransactionsService>();
            //#endif
            services.AddScoped<ITodoService, TodoService>();
            services.AddScoped<IResultExamplesService, ResultExamplesService>();
            //#endif

            #endregion

            return services;
        }
    }
}
