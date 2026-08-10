using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BlazorApp.Api;
using BlazorApp.Auth;
using BlazorApp.Components;
using Microsoft.EntityFrameworkCore;
using TestForge.Core.Infrastructure;
using BlazorApp.IoC;
using BlazorApp.Services;
using BlazorApp.Services.Auth;
using BlazorApp.Services.Groups;
using BlazorApp.Services.Run;
using BlazorApp.Services.Scenarios;
using BlazorApp.Services.Schedules;
using Hangfire;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using MudBlazor;
using MudBlazor.Services;
using Serilog;
using Serilog.Formatting.Elasticsearch;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents(options =>
{
    options.DetailedErrors = builder.Environment.IsDevelopment();
    options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(3);
    options.DisconnectedCircuitMaxRetained = 100;
});

builder.Host.UseSerilog(
    (ctx, lc) =>
        lc
            .Enrich.FromLogContext()
            .ReadFrom.Configuration(builder.Configuration)
            .WriteTo.Console(new ElasticsearchJsonFormatter())
);

var mockAuth = builder.Configuration.GetValue<bool>("MockAuth:Enabled");

// Sigurnosna brana — mock autentikacija nije dozvoljena u produkciji.
if (mockAuth && builder.Environment.IsProduction())
    throw new InvalidOperationException(
        "SIGURNOST: MockAuth:Enabled=true nije dozvoljeno u Production okruženju. " +
        "Postavi env var MockAuth__Enabled=false.");

if (!mockAuth)
{
    builder
        .Services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = AuthOptions.OidcScheme;
        })
        .AddCookie(
            CookieAuthenticationDefaults.AuthenticationScheme,
            options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.SlidingExpiration = true;
            }
        )
        .AddOpenIdConnect(
            AuthOptions.OidcScheme,
            options =>
            {
                builder.Configuration.GetSection("OpenIDConnectSettings").Bind(options);
                options.RequireHttpsMetadata = false;
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.ResponseType = OpenIdConnectResponseType.Code;
                // response_mode=query (KC vraća GET redirectom umjesto form_post POST-a) +
                // correlation/nonce cookie SameSite=Lax. Default (form_post + SameSite=None)
                // traži HTTPS pa "Correlation failed" preko plain HTTP-a. Lax se šalje na
                // top-level GET navigaciju → radi i preko IP/HTTP (isti site) i preko
                // HTTPS subdomena (cross-site top-level GET).
                options.ResponseMode = OpenIdConnectResponseMode.Query;
                options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                options.NonceCookie.SameSite = SameSiteMode.Lax;
                options.GetClaimsFromUserInfoEndpoint = true;
                options.SaveTokens = true;
                options.MapInboundClaims = false;
                options.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Name;
                options.TokenValidationParameters.RoleClaimType = "roles";
                options.MaxAge = TimeSpan.FromHours(8);
                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.Scope.Add("email");
                options.Scope.Add("roles");

                options.Events = new OpenIdConnectEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal?.Identity is ClaimsIdentity identity)
                        {
                            foreach (var roleClaim in identity.FindAll("roles").ToList())
                            {
                                if (!identity.HasClaim(ClaimTypes.Role, roleClaim.Value))
                                    identity.AddClaim(new Claim(ClaimTypes.Role, roleClaim.Value));
                            }
                        }

                        var username = context.Principal?.FindFirst("preferred_username")?.Value
                            ?? context.Principal?.FindFirst("name")?.Value
                            ?? "unknown";
                        var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();

                        context.HttpContext.RequestServices
                            .GetRequiredService<SecurityEventLogger>()
                            .LogLoginSuccess(username, ip);

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("AuthDiagnostics");
                        logger.LogError(
                            context.Exception,
                            "OIDC authentication failed. Path={Path}; Error={Error}",
                            context.HttpContext.Request.Path.Value,
                            context.ProtocolMessage?.Error);

                        context.HttpContext.RequestServices
                            .GetRequiredService<SecurityEventLogger>()
                            .LogLoginFailure(
                                "unknown",
                                context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                                context.Exception?.Message ?? AuditFailureReasons.InvalidCredentials);

                        return Task.CompletedTask;
                    },
                    OnRemoteFailure = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("AuthDiagnostics");
                        logger.LogError(
                            context.Failure,
                            "OIDC remote failure. Path={Path}; Error={Error}",
                            context.HttpContext.Request.Path.Value,
                            context.Request.Query["error"].ToString());

                        context.HttpContext.RequestServices
                            .GetRequiredService<SecurityEventLogger>()
                            .LogLoginFailure(
                                "unknown",
                                context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                                context.Request.Query["error"].ToString() is { Length: > 0 } e
                                    ? e : AuditFailureReasons.InvalidCredentials);

                        // Spriječi bubble-up u generičku 500 stranicu — preusmjeri na
                        // friendly stranicu s porukom i opcijom ponovne prijave.
                        context.Response.Redirect("/greska-prijave");
                        context.HandleResponse();
                        return Task.CompletedTask;
                    },
                };
            }
        );

    builder.Services.ConfigureCookieOidcRefresh(
        CookieAuthenticationDefaults.AuthenticationScheme,
        AuthOptions.OidcScheme);
    builder.Services.AddAuthorization();

    DependencyContainer.RegisterService(builder.Services);
    DependencyContainer.RegisterClients(builder.Services, builder.Configuration);
    DependencyContainer.RegisterTestForge(builder.Services, builder.Configuration);
}
else
{
    builder.Services.AddScoped<IUserContext, MockUserContext>();
    // HTTP-level auth — potrebno u .NET 8+ jer endpoint routing provjerava [Authorize]
    // na HTTP nivou, ne samo na Blazor komponentnom nivou.
    builder.Services.AddAuthentication("Mock")
        .AddScheme<AuthenticationSchemeOptions, MockHttpAuthHandler>("Mock", null);
    builder.Services.AddAuthorization();
    // Blazor-level auth — pruža AuthenticationState komponentama.
    builder.Services.AddScoped<
        Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider,
        MockAuthenticationStateProvider>();
    builder.Services.AddHttpClient("KeycloakAdmin");
    builder.Services.AddSingleton<IKeycloakAdminService, MockKeycloakAdminService>();
    builder.Services.AddSingleton<IAuditLogStore, InMemoryAuditLogStore>();
    builder.Services.AddScoped<SecurityEventLogger>();
    builder.Services.AddScoped<IdleTimeoutService>();
    builder.Services.AddHttpClient("ScenarioRunner");
    builder.Services.AddScoped<IScenarioRunner, ScenarioRunner>();
    builder.Services.AddScoped<IGroupTestExecutor, GroupTestExecutor>();
    builder.Services.AddScoped<TestRunStateService>();
    builder.Services.AddScoped<IXUnitTestRunner, XUnitTestRunner>();
    builder.Services.AddSingleton<IRunHistoryService, MockRunHistoryService>();
    builder.Services.AddSingleton<BlazorApp.Services.ApiKeys.IApiKeyService,
        BlazorApp.Services.ApiKeys.MockApiKeyService>();
    // Notifikacijski servisi i u mock modu.
    builder.Services.AddSingleton<BlazorApp.Services.Notifications.EmailSender>();
    builder.Services.AddSingleton<BlazorApp.Services.Notifications.SlackSender>();
    builder.Services.AddSingleton<BlazorApp.Services.Notifications.TeamsSender>();
    builder.Services.AddScoped<BlazorApp.Services.Notifications.INotificationService,
        BlazorApp.Services.Notifications.NotificationService>();
}

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

var mockSifarnik = builder.Configuration.GetValue<bool?>("MockSifarnik:Enabled") ?? mockAuth;
if (mockSifarnik)
    builder.Services.AddSingleton<ISifarnikService, MockSifarnikService>();
else
    builder.Services.AddScoped<ISifarnikService, SifarnikService>();

builder.Services.AddScoped<IScenarioImportExportService, ScenarioImportExportService>();
// US #5 — servis grupa testova (mock/real switch je u AddGroupServices, prati MockGroups:Enabled).
builder.Services.AddGroupServices(builder.Configuration);

// Generatori su stateless — nema zavisnosti na bazu ni auth, registruju se uvijek.
builder.Services.AddSingleton<TestForge.Core.Generation.RestTestGenerator>();
builder.Services.AddSingleton<TestForge.Core.Generation.BUnitTestGenerator>();
builder.Services.AddSingleton<TestForge.Core.Generation.PlaywrightE2eGenerator>();

// E2E runner — okida Playwright na GitHub Actions (workflow_dispatch) i vraća stanje.
// Stateless (samo HttpClient + config), registruje se uvijek (mock i real mod).
builder.Services.AddHttpClient("GitHubApi");
builder.Services.AddScoped<BlazorApp.Services.Run.IGitHubActionsE2eRunner,
    BlazorApp.Services.Run.GitHubActionsE2eRunner>();

// Formatteri izvještaja run-a (JUnit/TRX/HTML/JSON) — stateless, biraju se po formatu u report endpointu.
builder.Services.AddSingleton<TestForge.Core.Reporting.IRunReportFormatter, TestForge.Core.Reporting.JsonReportFormatter>();
builder.Services.AddSingleton<TestForge.Core.Reporting.IRunReportFormatter, TestForge.Core.Reporting.JUnitReportFormatter>();
builder.Services.AddSingleton<TestForge.Core.Reporting.IRunReportFormatter, TestForge.Core.Reporting.TrxReportFormatter>();
builder.Services.AddSingleton<TestForge.Core.Reporting.IRunReportFormatter, TestForge.Core.Reporting.HtmlReportFormatter>();

// TAG-37 — OpenAPI/Swagger parser (stateless) + HTTP klijent za dohvat swagger.json s URL-a.
builder.Services.AddSingleton<TestForge.Core.Parsing.IOpenApiEndpointParser,
    TestForge.Core.Parsing.OpenApiEndpointParser>();
builder.Services.AddHttpClient("SwaggerFetch");

// Servis scenarija — pravi EF Core kada MockAuth/MockScenarios nije aktivan.
builder.Services.AddScenarioServices(builder.Configuration);

// Hangfire rasporedi — PostgreSQL backend u pravom modu, in-memory mock u dev modu.
builder.Services.AddScheduleServices(builder.Configuration);

// CI/CD run servis — Singleton tracker jobova pokrenutih preko REST API-ja.
builder.Services.AddSingleton<BlazorApp.Services.Ci.ICiRunService, BlazorApp.Services.Ci.CiRunService>();

builder.Services.AddMudServices(cfg =>
{
    cfg.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    cfg.SnackbarConfiguration.PreventDuplicates = false;
    cfg.SnackbarConfiguration.NewestOnTop = true;
    cfg.SnackbarConfiguration.ShowCloseIcon = true;
    cfg.SnackbarConfiguration.VisibleStateDuration = 3000;
    cfg.SnackbarConfiguration.HideTransitionDuration = 300;
    cfg.SnackbarConfiguration.ShowTransitionDuration = 300;
});
builder.Services.AddScoped<ToastService>();
builder.Services.AddMemoryCache();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Iza reverse proxyja (nginx, TLS terminacija): vjeruj X-Forwarded-Proto/For da app
// zna da je zahtjev stigao kao HTTPS. Bez ovoga OIDC Secure cookie-ji i redirect URI
// se grade kao http → login puca iza proxyja.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Proxy je u Docker mreži (promjenjiva interna IP) — ne ograničavaj na poznate proxyje.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// DataProtection ključevi na trajni volume — da antiforgery/correlation/auth cookie-ji
// prežive restart kontejnera (inače se ključ regeneriše i svi enkriptovani cookie-ji se lome).
// Samo u kontejneru (non-Development): /keys je mountani volume. U Development/E2E app
// radi bare (dotnet run) gdje /keys ne postoji i nije writable → koristi default lokaciju.
var dataProtection = builder.Services.AddDataProtection().SetApplicationName("BlazorApp");
if (!builder.Environment.IsDevelopment())
    dataProtection.PersistKeysToFileSystem(new DirectoryInfo("/keys"));

// Health checks — /health (CI/CD + probe). Kad nije mock, provjerava i bazu i Keycloak.
var healthChecks = builder.Services.AddHealthChecks();
if (!mockAuth)
{
    healthChecks.AddCheck<BlazorApp.Health.DatabaseHealthCheck>("database");
    healthChecks.AddCheck<BlazorApp.Health.KeycloakHealthCheck>("keycloak");
}

var app = builder.Build();

// MORA biti prvi middleware — da scheme/IP budu ispravni prije auth/redirect logike.
app.UseForwardedHeaders();

// Pokrenuti EF Core seed samo kad MockAuth nije aktivan (postoji prava baza)
if (!mockAuth)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TestForgeDbContext>();
    await db.Database.MigrateAsync();
    await TestForgeSeed.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseCookiePolicy(new CookiePolicyOptions { Secure = CookieSecurePolicy.SameAsRequest });

if (!mockAuth)
{
    app.UseAuthentication();
    app.UseAuthorization();

    // Dashboard mora biti NAKON UseAuthentication da bi User.IsInRole() vidio claims.
    // U Development okruženju bez Keycloaka: nema auth filtera (slobodan pristup za testiranje).
    var dashboardAuth = app.Environment.IsDevelopment()
        ? Array.Empty<Hangfire.Dashboard.IDashboardAuthorizationFilter>()
        : (Hangfire.Dashboard.IDashboardAuthorizationFilter[])[new BlazorApp.Auth.HangfireDashboardAuthFilter()];

    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization  = dashboardAuth,
        DashboardTitle = "Test Generator Jobs",
        AppPath        = "/rasporedi",   // "Back to site" vodi na Rasporedi stranicu
        DisplayStorageConnectionString = false,
    });

    app.MapGet(
        "/authentication/login",
        (string? returnUrl) =>
            Results.Challenge(
                new AuthenticationProperties { RedirectUri = SafeLocal(returnUrl) },
                new[] { AuthOptions.OidcScheme }
            )
    );

    app.MapGet(
        "/authentication/logout",
        (HttpContext http) =>
        {
            var username = http.User.FindFirst("preferred_username")?.Value
                ?? http.User.Identity?.Name ?? "unknown";
            http.RequestServices
                .GetRequiredService<SecurityEventLogger>()
                .LogLogout(username, http.Connection.RemoteIpAddress?.ToString());

            return Results.SignOut(
                new AuthenticationProperties { RedirectUri = "/" },
                new[] { CookieAuthenticationDefaults.AuthenticationScheme, AuthOptions.OidcScheme }
            );
        }
    );

    app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
}
else
{
    app.UseAuthentication();
    app.UseAuthorization();

    // Mock mod: dashboard s InMemory storage-om, bez auth filtera.
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization  = [],
        DashboardTitle = "Test Generator Jobs (Mock)",
        AppPath        = "/rasporedi",
        DisplayStorageConnectionString = false,
    });

    app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
}

// Health endpoint (anoniman) — 200 ako su app + baza + Keycloak zdravi, inače 503.
app.MapHealthChecks("/health");

// CI/CD REST API — pokretanje grupa/tagova i polling statusa iz pipeline-a.
app.MapCiRunEndpoints();

app.Run();

static string SafeLocal(string? url) =>
    !string.IsNullOrWhiteSpace(url) && url.StartsWith('/') && !url.StartsWith("//") ? url : "/";
