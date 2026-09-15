using RBBH.TestAutomation.Api.Auth;

namespace RBBH.TestAutomation.UnitTests.Auth;

public sealed class KeycloakOptionsTests
{
    [Fact]
    public void IsConfigured_WhenAllRequiredValuesExist_ReturnsTrue()
    {
        var options = new KeycloakOptions
        {
            Authority = "https://keycloak.example.com/realms/rbbh",
            ClientId = "client-id",
            ClientSecret = "client-secret"
        };

        Assert.True(options.IsConfigured);
    }

    [Theory]
    [InlineData("", "client-id", "client-secret")]
    [InlineData("https://keycloak.example.com/realms/rbbh", "", "client-secret")]
    [InlineData("https://keycloak.example.com/realms/rbbh", "client-id", "")]
    public void IsConfigured_WhenRequiredValueIsMissing_ReturnsFalse(
        string authority,
        string clientId,
        string clientSecret)
    {
        var options = new KeycloakOptions
        {
            Authority = authority,
            ClientId = clientId,
            ClientSecret = clientSecret
        };

        Assert.False(options.IsConfigured);
    }
}
