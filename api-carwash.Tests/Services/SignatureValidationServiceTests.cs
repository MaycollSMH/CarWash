using System.Security.Cryptography;
using System.Text;
using CarWash.Api.Common.Security;
using Microsoft.Extensions.Configuration;
using CarWash.Api.Services;

namespace CarWash.Api.Tests.Services;

public class SignatureValidationServiceTests
{
    private static string GenerateSignature(string payload, string secret)
    {
        var key = Encoding.UTF8.GetBytes(secret);
        var data = Encoding.UTF8.GetBytes(payload);
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(data);
        return "sha256=" + Convert.ToHexString(hash).ToLowerInvariant();
    }

    [Fact]
    public void HmacValidator_ValidSignature_ReturnsTrue()
    {
        const string secret = "test-webhook-secret";
        const string payload = "{\"transactionId\":\"TXN-001\",\"amount\":150.00}";
        var signature = GenerateSignature(payload, secret);

        var result = HmacSignatureValidator.Validate(payload, signature, secret);

        result.Should().BeTrue();
    }

    [Fact]
    public void HmacValidator_InvalidSignature_ReturnsFalse()
    {
        var result = HmacSignatureValidator.Validate("payload", "sha256=invalidsignature", "secret");
        result.Should().BeFalse();
    }

    [Fact]
    public void HmacValidator_EmptySecret_ReturnsFalse()
    {
        var result = HmacSignatureValidator.Validate("payload", "sha256=abc123", string.Empty);
        result.Should().BeFalse();
    }

    [Fact]
    public void HmacValidator_EmptySignature_ReturnsFalse()
    {
        var result = HmacSignatureValidator.Validate("payload", string.Empty, "secret");
        result.Should().BeFalse();
    }

    [Fact]
    public void HmacValidator_Generate_ProducesValidatableSignature()
    {
        const string secret = "round-trip-secret";
        const string payload = "{\"test\":true}";

        var generated = HmacSignatureValidator.Generate(payload, secret);
        var valid = HmacSignatureValidator.Validate(payload, generated, secret);

        valid.Should().BeTrue();
    }

    [Fact]
    public void SignatureValidationService_UsesConfiguredSecret()
    {
        const string secret = "configured-secret";
        const string payload = "test-payload";
        var signature = GenerateSignature(payload, secret);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Awoara:WebhookSecret"] = secret
            })
            .Build();

        var service = new SignatureValidationService(config);
        var result = service.Validate(payload, signature);

        result.Should().BeTrue();
    }

    [Fact]
    public void SignatureValidationService_WrongSecret_ReturnsFalse()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Awoara:WebhookSecret"] = "correct-secret"
            })
            .Build();

        var service = new SignatureValidationService(config);
        var result = service.Validate("payload", GenerateSignature("payload", "wrong-secret"));

        result.Should().BeFalse();
    }
}
