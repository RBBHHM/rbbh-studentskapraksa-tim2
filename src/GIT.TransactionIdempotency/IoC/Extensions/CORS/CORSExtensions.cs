namespace GIT.TransactionIdempotency.IoC.Extensions.CORS
{
    public static class CORSExtensions
    {
        public static IServiceCollection AddCORSExtension(
        this IServiceCollection services
        )
        {
            ArgumentNullException.ThrowIfNull(services);
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins("https://localhost:7166", "http://localhost:5270")
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials();
                });
            });

            return services;
        }
    }
}
