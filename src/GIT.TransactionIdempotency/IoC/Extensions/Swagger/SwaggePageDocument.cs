using Microsoft.OpenApi.Models;
using System.Reflection;

namespace GIT.TransactionIdempotency.IoC.Extensions.Swagger
{
    public static class SwaggePageDocument
    {
        public static IServiceCollection SwaggerPageConfig(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                var title = Assembly.GetEntryAssembly()?.GetName().Name ?? "RBBH API Template";
                var version = Assembly.GetExecutingAssembly()?.GetName().Version!.ToString();
                var ver = $"v{version?.Split(".")[0]}" ?? "v1";

                options.SwaggerDoc(ver, new OpenApiInfo
                {
                    Version = version,
                    Title = title,
//#if (false)
                    Description = "*This template is used as a standard for creating new services in RBBH.* \n\n" +
        "**Each service includes:** \n\n" +
                      "* Swagger documentation " + "```https://swagger.io/``` \n\n" +
                      "* Metrics, Monitoring, and Alerting using Prometheus and Grafana " + "```https://prometheus.io/docs/visualization/grafana/``` \n\n" +
                      "* Authorization using OpenId Connect Configuration " + "```https://learn.microsoft.com/en-us/azure/active-directory/develop/v2-protocols-oidc``` \n\n" +
                      "* Loging system with Serilog " + "```https://serilog.net/``` " + "using Elasticsearch " + "```https://www.elastic.co/elasticsearch``` " + ", Vector " + "```https://vector.dev/``` " + "and Loki " + "```https://grafana.com/docs/loki/latest/get-started/```",
//#endif
                    Contact = new OpenApiContact
                    {
                        Name = "Tech Lead Student Name",
                        Email = "Tech Lead Student Email Contact"
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Faculty of Electrical Engineering, Sarajevo",
                        Url = new Uri("https://etf.unsa.ba/")
                    }
                });

                options.OperationFilter<AddCorrelationIdHeader>();

                // Include XML comments if available
                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
            });

            return services;
        }
    }
}
