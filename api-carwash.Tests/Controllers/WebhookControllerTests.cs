using CarWash.Api.Common.Dtos.Webhooks;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CarWash.Api.Tests.Controllers;

public class WebhookControllerTests
{
    private readonly Mock<IWebhookService> _service = new();
    private readonly Mock<ILogger<WebhookController>> _logger = new();

    private WebhookController CreateController()
    {
        var controller = new WebhookController(_service.Object, _logger.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    [Fact]
    public async Task Receive_ValidPaymentSuccess_ReturnsOk()
    {
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.success",
            TransactionId = "TXN-001",
            Amount = 150m,
            Currency = "HNL",
            MachineId = "MACHINE-001",
            WashProgramId = "PRG-01",
            WashProgramName = "Lavado Completo",
            Timestamp = DateTime.UtcNow
        };

        _service
            .Setup(s => s.ProcessAsync(It.IsAny<AwoaraWebhookDto>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new WebhookResponseDto
            {
                Received = true,
                Message = "Invoice generated successfully",
                TransactionId = "TXN-001"
            });

        var controller = CreateController();
        var result = await controller.Receive(dto);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = okResult.Value.Should().BeOfType<WebhookResponseDto>().Subject;
        body.Received.Should().BeTrue();
        body.TransactionId.Should().Be("TXN-001");
    }

    [Fact]
    public async Task Receive_InvalidSignature_ReturnsBadRequest()
    {
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.success",
            TransactionId = "TXN-002"
        };

        _service
            .Setup(s => s.ProcessAsync(It.IsAny<AwoaraWebhookDto>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(new WebhookResponseDto
            {
                Received = false,
                Message = "Invalid signature",
                TransactionId = "TXN-002"
            });

        var controller = CreateController();
        var result = await controller.Receive(dto);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Receive_ExtractsSignatureFromHeader()
    {
        var dto = new AwoaraWebhookDto { EventType = "payment.success", TransactionId = "TXN-003" };
        const string expectedSig = "sha256=abc123";

        string? capturedSignature = null;
        _service
            .Setup(s => s.ProcessAsync(It.IsAny<AwoaraWebhookDto>(), It.IsAny<string>(), It.IsAny<string>()))
            .Callback<AwoaraWebhookDto, string, string>((_, _, sig) => capturedSignature = sig)
            .ReturnsAsync(new WebhookResponseDto { Received = true, Message = "OK" });

        var controller = CreateController();
        controller.HttpContext.Request.Headers["X-Awoara-Signature"] = expectedSig;

        await controller.Receive(dto);

        capturedSignature.Should().Be(expectedSig);
    }
}
