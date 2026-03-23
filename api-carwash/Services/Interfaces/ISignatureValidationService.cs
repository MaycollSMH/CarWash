namespace CarWash.Api.Services.Interfaces;

public interface ISignatureValidationService
{
    bool Validate(string payload, string signature);
}
