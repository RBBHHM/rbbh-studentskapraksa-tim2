using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;

namespace GIT.TransactionIdempotency.IoC.Extensions.Authentication
{

    public static class AuthenticationServiceExtensions
    {
        /// <summary>
        /// To restrict access to your endpoints be sure to add [Authorize] attribute to your controller - UNCOMMENT THIS METHOD IF YOU CALL EXTERNAL CLIENTS WITH AUTHENTICATION 
        /// </summary>
        //public static IServiceCollection AddAuthenticationExtension(this IServiceCollection services, IConfiguration configuration)
        //{
        //    ArgumentNullException.ThrowIfNull(services);
        //    ArgumentNullException.ThrowIfNull(configuration);

        //    services.AddAuthentication(options =>
        //    {
        //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        //        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        //    })
        //    .AddJwtBearer(async options =>
        //    {
        //        var issuer = configuration.GetSection("JwtIssuerOptions:Issuer")?.Value?.ToString();
        //        var audience = configuration.GetSection("JwtIssuerOptions:Audience")?.Value?.ToString();
        //        var wellKnown = configuration.GetSection("JwtIssuerOptions:WellKnown")?.Value?.ToString();

        //        var configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
        //            issuer + wellKnown,
        //            new OpenIdConnectConfigurationRetriever());

        //        var config = await configurationManager.GetConfigurationAsync(CancellationToken.None).ConfigureAwait(false);

        //        options.TokenValidationParameters = new TokenValidationParameters
        //        {
        //            TryAllIssuerSigningKeys = true,
        //            RequireExpirationTime = true,
        //            ValidateAudience = false,
        //            RequireSignedTokens = true,
        //            ValidateIssuer = true,
        //            ValidIssuer = issuer,
        //            ValidateIssuerSigningKey = true,
        //            IssuerSigningKeys = config.SigningKeys,
        //            ValidateLifetime = true,
        //            ClockSkew = TimeSpan.Zero // Allow for some drift in server time
        //        };

        //        options.AutomaticRefreshInterval = new TimeSpan(0, 0, 10, 0); // 10 minutes
        //        options.RefreshInterval = new TimeSpan(0, 0, 0, 10); // 10 seconds

        //        options.Events = new JwtBearerEvents
        //        {
        //            OnAuthenticationFailed = context =>
        //            {
        //                if (context.Exception is SecurityTokenExpiredException)
        //                {
        //                    context.Response.Headers.Append("Token-Expired", "true");
        //                }

        //                if (context.Exception is SecurityTokenInvalidSigningKeyException)
        //                {
        //                    context.Response.Headers.Append("SigningKey", "true");
        //                }
        //                return Task.CompletedTask;
        //            }
        //        };
        //    });

        //    return services;
        //}
    }
}
