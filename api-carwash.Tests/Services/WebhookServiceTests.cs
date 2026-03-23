using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Webhooks;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;
using CarWash.Api.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CarWash.Api.Tests.Services;

public class WebhookServiceTests
{
    private readonly Mock<ISignatureValidationService> _sigValidator = new();
    private readonly Mock<IWebhookEventRepository> _webhookRepo = new();
    private readonly Mock<ITransactionRepository> _transactionRepo = new();
    private readonly Mock<IInvoiceRepository> _invoiceRepo = new();
    private readonly Mock<IAuditLogRepository> _auditRepo = new();
    private readonly Mock<IYaloCobroClient> _yaloClient = new();
    private readonly Mock<ILogger<WebhookService>> _logger = new();

    private IConfiguration BuildConfig(int maxRetries = 1, int retryDelay = 0) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TaxRate"] = "0.15",
                ["YaloCobro:MaxRetries"] = maxRetries.ToString(),
                ["YaloCobro:RetryDelaySeconds"] = retryDelay.ToString()
            })
            .Build();

    private WebhookService CreateService(IConfiguration? config = null) => new(
        _sigValidator.Object,
        _webhookRepo.Object,
        _transactionRepo.Object,
        _invoiceRepo.Object,
        _auditRepo.Object,
        _yaloClient.Object,
        config ?? BuildConfig(),
        _logger.Object);

    private void SetupBasicMocks(bool signatureValid = true)
    {
        _sigValidator.Setup(s => s.Validate(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(signatureValid);
        _webhookRepo.Setup(r => r.AddAsync(It.IsAny<WebhookEvent>()))
            .Returns(Task.CompletedTask);
        _webhookRepo.Setup(r => r.UpdateAsync(It.IsAny<WebhookEvent>()))
            .Returns(Task.CompletedTask);
        _transactionRepo.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
            .Returns(Task.CompletedTask);
        _transactionRepo.Setup(r => r.UpdateAsync(It.IsAny<Transaction>()))
            .Returns(Task.CompletedTask);
        _invoiceRepo.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);
        _invoiceRepo.Setup(r => r.UpdateAsync(It.IsAny<Invoice>()))
            .Returns(Task.CompletedTask);
        _invoiceRepo.Setup(r => r.AddRetryLogAsync(It.IsAny<RetryLog>()))
            .Returns(Task.CompletedTask);
        _auditRepo.Setup(r => r.LogAsync(
                It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<string?>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task ProcessAsync_InvalidSignature_ReturnsNotReceived()
    {
        SetupBasicMocks(signatureValid: false);

        var service = CreateService();
        var dto = new AwoaraWebhookDto { EventType = "payment.success", TransactionId = "TXN-001" };

        var result = await service.ProcessAsync(dto, "{}", "bad-signature");

        result.Received.Should().BeFalse();
        result.Message.Should().ContainEquivalentOf("signature");
        _yaloClient.Verify(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()), Times.Never);
    }

    [Fact]
    public async Task ProcessAsync_PaymentFailed_NoInvoiceGenerated()
    {
        SetupBasicMocks(signatureValid: true);

        var service = CreateService();
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.failed",
            TransactionId = "TXN-002",
            FailureReason = "Insufficient funds"
        };

        var result = await service.ProcessAsync(dto, "{}", "valid-sig");

        result.Received.Should().BeTrue();
        result.Message.Should().Contain("failure");
        _yaloClient.Verify(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()), Times.Never);
        _transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Never);
    }

    [Fact]
    public async Task ProcessAsync_UnknownEventType_ReturnsReceivedButIgnored()
    {
        SetupBasicMocks(signatureValid: true);

        var service = CreateService();
        var dto = new AwoaraWebhookDto
        {
            EventType = "machine.offline",
            TransactionId = "TXN-003"
        };

        var result = await service.ProcessAsync(dto, "{}", "valid-sig");

        result.Received.Should().BeTrue();
        result.Message.Should().ContainEquivalentOf("ignored");
        _yaloClient.Verify(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()), Times.Never);
    }

    [Fact]
    public async Task ProcessAsync_PaymentSuccess_CallsYaloCobro()
    {
        SetupBasicMocks(signatureValid: true);
        _yaloClient.Setup(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()))
            .ReturnsAsync(new YaloCobroInvoiceResponseDto
            {
                InvoiceId = "INV-YALO-001",
                Status = "Generated",
                GeneratedAt = DateTime.UtcNow
            });

        var service = CreateService();
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.success",
            TransactionId = "TXN-004",
            MachineId = "MACHINE-001",
            Amount = 200m,
            Currency = "HNL",
            WashProgramId = "PRG-01",
            WashProgramName = "Lavado Premium",
            PaymentMethod = "NFC",
            DeliveryChannel = "Print",
            Timestamp = DateTime.UtcNow
        };

        var result = await service.ProcessAsync(dto, "{}", "valid-sig");

        result.Received.Should().BeTrue();
        result.Message.Should().Contain("generated");
        _yaloClient.Verify(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()), Times.Once);
        _transactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
        _invoiceRepo.Verify(r => r.AddAsync(It.IsAny<Invoice>()), Times.Once);
    }

    [Fact]
    public async Task ProcessAsync_YaloCobroFails_MarksInvoiceFailed()
    {
        SetupBasicMocks(signatureValid: true);
        _yaloClient.Setup(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()))
            .ThrowsAsync(new HttpRequestException("Service unavailable"));

        var service = CreateService(BuildConfig(maxRetries: 1, retryDelay: 0));
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.success",
            TransactionId = "TXN-005",
            MachineId = "MACHINE-001",
            Amount = 100m,
            Currency = "HNL",
            WashProgramId = "PRG-01",
            WashProgramName = "Lavado Basico",
            PaymentMethod = "NFC",
            DeliveryChannel = "Print",
            Timestamp = DateTime.UtcNow
        };

        var result = await service.ProcessAsync(dto, "{}", "valid-sig");

        result.Received.Should().BeTrue();
        result.Message.Should().Contain("failed");
        _invoiceRepo.Verify(r => r.UpdateAsync(It.Is<Invoice>(i => i.Status == "Failed")), Times.Once);
    }

    [Fact]
    public async Task ProcessAsync_CalculatesTaxCorrectly()
    {
        SetupBasicMocks(signatureValid: true);

        Transaction? capturedTransaction = null;
        _transactionRepo.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
            .Callback<Transaction>(t => capturedTransaction = t)
            .Returns(Task.CompletedTask);

        _yaloClient.Setup(c => c.CreateInvoiceAsync(It.IsAny<CreateYaloCobroInvoiceDto>()))
            .ReturnsAsync(new YaloCobroInvoiceResponseDto { InvoiceId = "INV-X", Status = "Generated", GeneratedAt = DateTime.UtcNow });

        var service = CreateService();
        var dto = new AwoaraWebhookDto
        {
            EventType = "payment.success",
            TransactionId = "TXN-TAX",
            Amount = 100m,
            Currency = "HNL",
            WashProgramId = "P1",
            WashProgramName = "Test",
            MachineId = "M1",
            DeliveryChannel = "Print",
            Timestamp = DateTime.UtcNow
        };

        await service.ProcessAsync(dto, "{}", "valid-sig");

        capturedTransaction.Should().NotBeNull();
        capturedTransaction!.TaxAmount.Should().Be(15m);       // 100 * 0.15
        capturedTransaction.TotalAmount.Should().Be(115m);     // 100 + 15
    }
}
