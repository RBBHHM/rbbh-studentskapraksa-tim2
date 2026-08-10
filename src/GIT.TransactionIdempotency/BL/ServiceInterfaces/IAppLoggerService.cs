namespace GIT.TransactionIdempotency.BL.ServiceInterfaces
{
    /// <summary>
    /// Serilog wrapper with custom santization
    /// </summary>
    /// <typeparam name="T">Consuming class.</typeparam>
    public interface IAppLoggerService<in T> where T : class
    {
        public void LogInformation(string message, params object[] args);
        public void LogWarning(string message, params object[] args);
        public void LogError(Exception ex, string message, params object[] args);
        public void LogError(string message, params object[] args);
        public void LogCritical(Exception ex, string message, params object[] args);
        public void LogCritical(string message, params object[] args);
    }
}
