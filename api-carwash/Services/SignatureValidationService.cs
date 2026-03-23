using CarWash.Api.Common.Security;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class SignatureValidationService : ISignatureValidationService
{
    private readonly IConfiguration _config;

    public SignatureValidationService(IConfiguration config)
    {
        _config = config;
    }

    public bool Validate(string payload, string signature)
    {
        var secret = _config["Awoara:WebhookSecret"] ?? string.Empty;
        return HmacSignatureValidator.Validate(payload, signature, secret);
    }
}
