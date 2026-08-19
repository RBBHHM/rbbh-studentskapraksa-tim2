using Microsoft.Data.SqlClient;

namespace RBBH.TestAutomation.Api.Infrastructure;

public static class SqlServerConnectionFactory
{
    public static string? Resolve(IConfiguration configuration)
    {
        var direct = configuration.GetConnectionString("Default");
        if (!string.IsNullOrWhiteSpace(direct)) return direct;

        var server = configuration["TEST_AUTOMATION_SERVER_NAME"];
        var database = configuration["TEST_AUTOMATION_DATABASE"];
        if (string.IsNullOrWhiteSpace(server) || string.IsNullOrWhiteSpace(database)) return null;

        var trusted = configuration.GetValue<bool?>("TEST_AUTOMATION_TRUSTED_CONNECTION") ?? true;
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            IntegratedSecurity = trusted,
            Encrypt = true,
            TrustServerCertificate = configuration.GetValue<bool?>("TEST_AUTOMATION_TRUST_SERVER_CERTIFICATE") ?? false,
            MultipleActiveResultSets = true,
            ConnectTimeout = 15,
            ConnectRetryCount = 3,
            ConnectRetryInterval = 5,
            Pooling = true,
            MinPoolSize = 5,
            MaxPoolSize = 100
        };
        if (!trusted)
        {
            builder.UserID = configuration["TEST_AUTOMATION_DB_USER"];
            builder.Password = configuration["TEST_AUTOMATION_DB_PASSWORD"];
        }
        return builder.ConnectionString;
    }
}
