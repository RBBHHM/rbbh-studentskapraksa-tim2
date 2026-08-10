using dotenv.net;
using GIT.TransactionIdempotency.IoC;
using GIT.TransactionIdempotency.IoC.Extensions.Health;
using GIT.TransactionIdempotency.IoC.Extensions.HTTPMetricsExtension;
using GIT.TransactionIdempotency.IoC.Extensions.Security;
using GIT.TransactionIdempotency.IoC.Extensions.Swagger;
using GIT.TransactionIdempotency.IoC.Middleware;

// Loading env variables from .env file
DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection
builder.Services.AddServicesExtensions(builder.Configuration, builder.Environment, builder.Host);

// Build app
var app = builder.Build();

// Enable Swagger page (dostupan u svim okruženjima uključujući Docker)
app.UseSwaggerExtension();

// Add Correlation Id header
app.UseMiddleware<IncludeCorrelationIDMiddleware>();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.AddCSPConfig();

app.AddHTTPMetricsExtension();

app.MapCustomHealthChecks();

app.UseHttpsRedirection();

//#if (IsAPI)
// Use CORS for API projects
app.UseCors();
//#endif

app.UseAuthorization();

app.MapControllers();

app.Run();

// Izlaže auto-generisanu Program klasu kao public da je WebApplicationFactory<Program>
// može koristiti iz bilo kojeg test projekta (ne samo onih u InternalsVisibleTo).
// Standardni obrazac za WebApplicationFactory integracijske testove.
public partial class Program { }
