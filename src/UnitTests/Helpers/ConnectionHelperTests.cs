using Microsoft.Extensions.Configuration;
using GIT.TransactionIdempotency.Helpers.Utils;

namespace UnitTests.Helpers
{
    public class ConnectionHelperTests
    {
        [Fact]
        public void BuildConnection_WhenConnectionStringExists_ReturnsIt()
        {
            // Arrange
            const string dbName = "MYDB";
            const string expected = "Host=localhost;Database=mydatabase;Username=myuser;Password=mypassword";

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [$"ConnectionStrings:{dbName}"] = expected
                })
                .Build();

            // Act
            var result = ConnectionHelper.BuildConnection(configuration, dbName);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void BuildConnection_WhenConnectionStringMissing_ThrowsInvalidOperationException()
        {
            // Arrange
            var configuration = new ConfigurationBuilder().Build();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => ConnectionHelper.BuildConnection(configuration, "TRANIDEMPOTENCY"));
        }
    }
}
