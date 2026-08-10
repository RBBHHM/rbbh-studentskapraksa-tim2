using BlazorApp.Auth;
using BlazorApp.Middlewares;
using BlazorApp.Services;
using BlazorApp.Services.ApiKeys;
using BlazorApp.Services.Auth;
using BlazorApp.Services.Notifications;
using BlazorApp.Services.Run;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TestForge.Core.Generation;
using TestForge.Core.Infrastructure;
using TestForge.Core.Repositories;

namespace BlazorApp.IoC
{
    public class DependencyContainer
    {
        /// <summary>
        /// Registracija autentikacijskih i pratećih servisa — Keycloak OIDC (jedini tok).
        /// Login/logout idu preko /authentication/* endpointa; cookie principal teče u
        /// InteractiveServer circuit preko OidcRevalidatingAuthenticationStateProvider.
        /// </summary>
        public static void RegisterService(IServiceCollection services)
        {
            // Server-side provider koji preuzme cookie principal tokom SSR i drži ga
            // za životni vijek InteractiveServer circuita.
            services.AddScoped<AuthenticationStateProvider,
                OidcRevalidatingAuthenticationStateProvider>();

            // Token refresh handler za odlazne API pozive (CookieOidcRefresher je
            // registrovan kroz ConfigureCookieOidcRefresh u Program.cs).
            services.AddTransient<RequestMessageHandler>(sp => new RequestMessageHandler(
                sp.GetRequiredService<IHttpContextAccessor>(),
                sp.GetRequiredService<ILogger<RequestMessageHandler>>(),
                sp.GetRequiredService<CookieOidcRefresher>(),
                sp.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>(),
                AuthOptions.OidcScheme
            ));

            // Typed pristup podacima prijavljenog korisnika — čita iz OIDC cookie principal-a.
            services.AddScoped<IUserContext, KeycloakUserContext>();

            // Keycloak Admin REST klijent — čita/dodjeljuje role (service account realm-admin).
            services.AddHttpClient("KeycloakAdmin");
            services.AddScoped<IKeycloakAdminService, KeycloakAdminService>();

            // ── Nezavisni servisi ────────────────────────────────────────────
            // Idle timeout — Scoped, per-circuit timer.
            services.AddScoped<IdleTimeoutService>();

            // Audit log — Singleton store (globalni pregled) + Scoped logger.
            // Upisuje se iz OIDC events u Program.cs (login/logout).
            // DbAuditLogStore perzistira u Postgres (security_audit_log) — preživi
            // restart; mock/dev tok (Program.cs else-grana) koristi InMemoryAuditLogStore.
            services.AddSingleton<IAuditLogStore, DbAuditLogStore>();
            services.AddScoped<SecurityEventLogger>();

            // Live runner — izvršava REST scenarije uživo (HTTP) i vraća prolaz/pad.
            // Zaseban HTTP klijent (ne dijeli token handler s backend pozivima).
            services.AddHttpClient("ScenarioRunner");
            services.AddScoped<IScenarioRunner, ScenarioRunner>();
            services.AddScoped<IGroupTestExecutor, GroupTestExecutor>();

            // Dijeljeno run-stanje (header Pokreni ↔ sidebar indikator ↔ Scenariji tab).
            services.AddScoped<TestRunStateService>();

            // Pravi xUnit runner (opcija A) — kompajlira generisani projekt i pokreće `dotnet test`.
            services.AddScoped<IXUnitTestRunner, XUnitTestRunner>();

            // Notifikacijski servisi (email, Slack, Teams).
            services.AddSingleton<EmailSender>();
            services.AddSingleton<SlackSender>();
            services.AddSingleton<TeamsSender>();
            services.AddScoped<INotificationService, NotificationService>();
        }

        /// <summary>
        /// Registracija HTTP klijenata za pozive na backend API.
        /// Bearer token na odlazne pozive dodaje RequestMessageHandler.
        /// </summary>
        public static void RegisterClients(
            IServiceCollection services,
            IConfiguration Configuration
        )
        {
            services
                .AddHttpClient(
                    "DataProducts",
                    c =>
                    {
                        c.BaseAddress = new Uri(
                            Configuration["ApiUrl"]?.ToString() ?? string.Empty
                        );
                        c.DefaultRequestHeaders.Add("Accept", "application/json");
                    }
                )
                .AddHttpMessageHandler<RequestMessageHandler>();
        }

        public static void RegisterTestForge(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TestForgeDbContext>(opts =>
                opts.UseNpgsql(configuration.GetConnectionString("Postgres")));

            // audit_log writer (Dapper) — mora prije repozitorija koji ga injektaju.
            services.AddScoped<ITestForgeAuditWriter, DapperTestForgeAuditWriter>();

            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IScenarioRepository, ScenarioRepository>();
            services.AddScoped<IRunRepository, RunRepository>();
            services.AddScoped<IRunHistoryService, RunHistoryService>();
            services.AddScoped<IApiKeyService, ApiKeyService>();
        }
    }
}
