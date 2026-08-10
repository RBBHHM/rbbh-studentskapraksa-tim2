using BlazorApp.Jobs;
using Hangfire;
using Hangfire.Console;
using Hangfire.InMemory;
using Hangfire.PostgreSql;

namespace BlazorApp.Services.Schedules;

public static class ScheduleServiceRegistration
{
    public static void AddScheduleServices(this IServiceCollection services, IConfiguration cfg)
    {
        var useMock = cfg.GetValue<bool?>("MockGroups:Enabled") ?? cfg.GetValue<bool>("MockAuth:Enabled");

        if (useMock)
        {
            // Mock mod: InMemory Hangfire storage da /hangfire ruta postoji za pregled.
            // ScheduleService nije registrovan — UI koristi MockScheduleService.
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseInMemoryStorage());

            services.AddSingleton<IScheduleService, MockScheduleService>();
            return;
        }

        var connStr = cfg.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres nije konfigurisan.");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(opts => opts.UseNpgsqlConnection(connStr), new PostgreSqlStorageOptions
            {
                SchemaName        = "hangfire",
                QueuePollInterval = TimeSpan.FromSeconds(15),
            })
            // Live log output u Dashboard-u (Hangfire Console).
            .UseConsole()
            // Retention: 7 dana uspjesni, 30 dana neuspjeli.
            .UseFilter(new RetentionPolicyAttribute()));

        services.AddHangfireServer(opts =>
        {
            opts.Queues      = ["critical", "default", "low"];
            opts.WorkerCount = 5;
        });

        services.AddScoped<GroupTestJob>();
        services.AddScoped<IScheduleService, ScheduleService>();
    }
}
