using Serilog;
using Serilog.Formatting.Elasticsearch;
using Serilog.Sinks.SystemConsole.Themes;

namespace GIT.TransactionIdempotency.IoC.Extensions.Logging
{
    public static class SerilogExtensions
    {
        public static IHostBuilder AddSerilogExtension(this IHostBuilder hostBuilder)
        {
            ArgumentNullException.ThrowIfNull(hostBuilder);

            // Hijack project to use Serilog instead of the default Microsoft ILogger
            // This means Serilog will be used for all logs (including those on startup)
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(theme:AnsiConsoleTheme.Code)
                .CreateLogger();

            return hostBuilder.UseSerilog(
                (context, options) =>
                    options
                        .ReadFrom.Configuration(context.Configuration)
                        .Enrich.FromLogContext()
                        .Enrich.With(new HeaderEnricher(new HttpContextAccessor()))
                        .WriteTo.Console(new ElasticsearchJsonFormatter())
            );
        }
    }
}
