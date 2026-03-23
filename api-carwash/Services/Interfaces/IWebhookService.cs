using CarWash.Api.Common.Dtos.Webhooks;

namespace CarWash.Api.Services.Interfaces;

public interface IWebhookService
{
    Task<WebhookResponseDto> ProcessAsync(AwoaraWebhookDto dto, string rawPayload, string signature);
}
