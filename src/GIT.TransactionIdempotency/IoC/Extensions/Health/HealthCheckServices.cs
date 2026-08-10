using GIT.TransactionIdempotency.Helpers.Utils;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GIT.TransactionIdempotency.IoC.Extensions.Health
{
    public static class HealthCheckServices
    {
        public static IServiceCollection AddSelftHealthCheck(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy("Service is alive"));

            return services;
        }

        public static IServiceCollection AddDependencyHealthCheck(this IServiceCollection services, IConfiguration configuration, string dbName)
        {
            var connectionString = ConnectionHelper.BuildConnection(configuration, dbName);

            services.AddHealthChecks()
                .AddNpgSql(
                    connectionString,
                    name: dbName,
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "ready" }
                );

            return services;
        }
    }
}
