namespace GIT.TransactionIdempotency.Helpers.Utils
{
    public static class ConnectionHelper
    {
        public static string BuildConnection(IConfiguration configuration, string dbName)
        {
            return configuration.GetConnectionString(dbName)
                ?? throw new InvalidOperationException($"Connection string '{dbName}' nije pronađen u konfiguraciji.");
        }
    }
}
