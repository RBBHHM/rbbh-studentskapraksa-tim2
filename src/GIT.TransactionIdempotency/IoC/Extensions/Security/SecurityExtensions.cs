namespace GIT.TransactionIdempotency.IoC.Extensions.Security
{
    public static class SecurityExtensions
    {
        public static void AddCSPConfig(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
                context.Response.Headers.Add("X-Frame-Options", "DENY");
                context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
                await next();
            });
        }
    }
}
