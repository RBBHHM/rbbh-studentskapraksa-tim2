using GIT.TransactionIdempotency.DL.Entities.TranIdempotency.DB;
using GIT.TransactionIdempotency.Helpers.Constants;
using GIT.TransactionIdempotency.Helpers.Utils;

using Microsoft.EntityFrameworkCore;

namespace GIT.TransactionIdempotency.IoC.Extensions.Databases
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabaseExtension(
        this IServiceCollection services,
        IConfiguration configuration
        )
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            services.AddDbContext<tranIdempotencyContext>(options =>
            {
                options.UseNpgsql(ConnectionHelper.BuildConnection(configuration, DBName.TRANIDEMPOTENCY));
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            return services;
        }
    }
}
