using CarWash.Api.Models;
using CarWash.Api.Services;
using Microsoft.Extensions.Configuration;

namespace CarWash.Api.Tests.Services;

public class TokenServiceTests
{
    [Fact]
    public void CreateToken_ReturnsValidJwtString()
    {
        // Arrange
        var inMemorySettings = new Dictionary<string, string?> {
            {"Jwt:Key", "SuperSecretKeyForTestingPurposes123456!"},
            {"Jwt:Issuer", "CarWashApi"},
            {"Jwt:Audience", "CarWashUser"},
            {"Jwt:ExpireMinutes", "60"}
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var service = new TokenService(configuration);
        var user = new User { Id = 1, Username = "testuser", Role = new Role { Name = "Admin" } };

        // Act
        var token = service.CreateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3); // Header, Payload, Signature
    }
}
