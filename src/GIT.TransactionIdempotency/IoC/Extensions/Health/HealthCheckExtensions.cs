using GIT.TransactionIdempotency.Helpers.Constants;

namespace GIT.TransactionIdempotency.IoC.Extensions.Health
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddHealthCheckExtension(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            services.AddSelftHealthCheck();
            services.AddDependencyHealthCheck(configuration, DBName.TRANIDEMPOTENCY);

            return services;
        }
    }
}
