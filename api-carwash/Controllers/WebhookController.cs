using System.Text.Json;
using CarWash.Api.Common.Dtos.Webhooks;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

/// <summary>
/// Receives webhook events from AWOARA payment machines.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WebhookController : ControllerBase
{
    private readonly IWebhookService _webhookService;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(IWebhookService webhookService, ILogger<WebhookController> logger)
    {
        _webhookService = webhookService;
        _logger = logger;
    }

    /// <summary>
    /// Recibe y procesa un evento de Webhook enviado por las máquinas AWOARA.
    /// </summary>
    /// <remarks>
    /// Este endpoint valida la firma HMAC enviada en el header 'X-Awoara-Signature' para asegurar la autenticidad del origen.
    /// </remarks>
    /// <param name="dto">Cuerpo del evento (payment.success o payment.failed).</param>
    /// <returns>Confirmación de recepción y procesamiento.</returns>
    /// <response code="200">Evento recibido y procesado correctamente.</response>
    /// <response code="400">Si el evento es inválido o la firma de seguridad falló.</response>
    [HttpPost("awoara")]
    [ProducesResponseType(typeof(WebhookResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(WebhookResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Receive([FromBody] AwoaraWebhookDto dto)
    {
        Request.Headers.TryGetValue("X-Awoara-Signature", out var signature);

        // Re-serialize the deserialized DTO for consistent signature validation.
        var rawPayload = JsonSerializer.Serialize(dto, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        _logger.LogInformation(
            "Webhook received: EventType={EventType}, TransactionId={TransactionId}, MachineId={MachineId}",
            dto.EventType, dto.TransactionId, dto.MachineId);

        var result = await _webhookService.ProcessAsync(dto, rawPayload, signature.ToString());

        return result.Received ? Ok(result) : BadRequest(result);
    }
}
