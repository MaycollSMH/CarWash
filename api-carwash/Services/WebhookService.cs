using System.Text.Json;
using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Webhooks;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Services;

public class WebhookService : IWebhookService
{
    private readonly ISignatureValidationService _signatureValidator;
    private readonly IWebhookEventRepository _webhookRepo;
    private readonly ITransactionRepository _transactionRepo;
    private readonly IInvoiceRepository _invoiceRepo;
    private readonly IAuditLogRepository _auditRepo;
    private readonly IYaloCobroClient _yaloClient;
    private readonly IConfiguration _config;
    private readonly ILogger<WebhookService> _logger;

    public WebhookService(
        ISignatureValidationService signatureValidator,
        IWebhookEventRepository webhookRepo,
        ITransactionRepository transactionRepo,
        IInvoiceRepository invoiceRepo,
        IAuditLogRepository auditRepo,
        IYaloCobroClient yaloClient,
        IConfiguration config,
        ILogger<WebhookService> logger)
    {
        _signatureValidator = signatureValidator;
        _webhookRepo = webhookRepo;
        _transactionRepo = transactionRepo;
        _invoiceRepo = invoiceRepo;
        _auditRepo = auditRepo;
        _yaloClient = yaloClient;
        _config = config;
        _logger = logger;
    }

    public async Task<WebhookResponseDto> ProcessAsync(AwoaraWebhookDto dto, string rawPayload, string signature)
    {
        // 1. Validate signature and persist the webhook event
        var webhookEvent = new WebhookEvent
        {
            RawPayload = rawPayload,
            EventType = dto.EventType,
            TransactionId = dto.TransactionId,
            MachineId = dto.MachineId,
            Signature = signature
        };

        var isValid = _signatureValidator.Validate(rawPayload, signature);
        webhookEvent.IsSignatureValid = isValid;

        if (!isValid)
        {
            webhookEvent.Status = "Discarded";
            webhookEvent.ErrorMessage = "Invalid HMAC signature";
            await _webhookRepo.AddAsync(webhookEvent);
            await _auditRepo.LogAsync(
                "WebhookSignatureInvalid",
                dto.TransactionId,
                null,
                "Webhook discarded: invalid HMAC signature",
                "Warning");

            _logger.LogWarning(
                "Webhook with invalid signature received for transaction {TxId}",
                dto.TransactionId);

            return new WebhookResponseDto
            {
                Received = false,
                Message = "Invalid signature",
                TransactionId = dto.TransactionId
            };
        }

        await _webhookRepo.AddAsync(webhookEvent);

        // 2. Handle payment.failed events
        if (dto.EventType == "payment.failed")
        {
            webhookEvent.Status = "Processed";
            webhookEvent.ProcessedAt = DateTime.UtcNow;
            await _webhookRepo.UpdateAsync(webhookEvent);
            await _auditRepo.LogAsync(
                "PaymentFailed",
                dto.TransactionId,
                null,
                $"Payment failed: {dto.FailureReason}",
                "Warning");

            return new WebhookResponseDto
            {
                Received = true,
                Message = "Payment failure recorded",
                TransactionId = dto.TransactionId
            };
        }

        // 3. Ignore unknown event types
        if (dto.EventType != "payment.success")
        {
            webhookEvent.Status = "Discarded";
            await _webhookRepo.UpdateAsync(webhookEvent);

            return new WebhookResponseDto
            {
                Received = true,
                Message = $"Event type '{dto.EventType}' ignored",
                TransactionId = dto.TransactionId
            };
        }

        // 4. Process successful payment — compute tax and create transaction
        var taxRate = _config.GetValue<decimal>("TaxRate", 0.15m);
        var taxAmount = Math.Round(dto.Amount * taxRate, 2);
        var totalAmount = dto.Amount + taxAmount;

        var transaction = new Transaction
        {
            AwoaraTransactionId = dto.TransactionId,
            MachineId = dto.MachineId,
            WashProgramId = dto.WashProgramId,
            WashProgramName = dto.WashProgramName,
            Amount = dto.Amount,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            Currency = dto.Currency,
            PaymentMethod = dto.PaymentMethod,
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            CustomerName = dto.CustomerName,
            DeliveryChannel = dto.DeliveryChannel,
            TransactionDate = dto.Timestamp,
            WebhookEventId = webhookEvent.Id,
            Status = "Pending"
        };

        await _transactionRepo.AddAsync(transaction);

        // 5. Build invoice request for Yalo Cobro
        var orderNumber = $"CW-{dto.TransactionId}";
        var invoiceRequest = new CreateYaloCobroInvoiceDto
        {
            OrderNumber = orderNumber,
            CustomerName = dto.CustomerName ?? "Cliente General",
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            TaxRate = taxRate,
            Currency = dto.Currency,
            DeliveryChannel = dto.DeliveryChannel,
            DeliveryAddress = dto.CustomerEmail ?? dto.CustomerPhone,
            Items = new List<InvoiceLineItemDto>
            {
                new InvoiceLineItemDto
                {
                    Description = dto.WashProgramName,
                    Quantity = 1,
                    UnitPrice = dto.Amount,
                    Total = dto.Amount
                }
            }
        };

        var invoice = new Invoice
        {
            OrderNumber = orderNumber,
            AwoaraTransactionId = dto.TransactionId,
            CustomerName = invoiceRequest.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            Subtotal = dto.Amount,
            TaxAmount = taxAmount,
            Total = totalAmount,
            Currency = dto.Currency,
            DeliveryChannel = dto.DeliveryChannel,
            DeliveryAddress = invoiceRequest.DeliveryAddress,
            Status = "Pending"
        };

        await _invoiceRepo.AddAsync(invoice);

        // Link invoice to transaction
        transaction.InvoiceId = invoice.Id;
        await _transactionRepo.UpdateAsync(transaction);

        // 6. Attempt to generate invoice in Yalo Cobro with retry logic
        var maxRetries = _config.GetValue<int>("YaloCobro:MaxRetries", 3);
        var retryDelaySeconds = _config.GetValue<int>("YaloCobro:RetryDelaySeconds", 5);
        Exception? lastException = null;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            var retryLog = new RetryLog
            {
                InvoiceId = invoice.Id,
                AttemptNumber = attempt,
                RequestPayload = JsonSerializer.Serialize(invoiceRequest),
                AttemptedAt = DateTime.UtcNow
            };

            try
            {
                var result = await _yaloClient.CreateInvoiceAsync(invoiceRequest);

                invoice.YaloCobroInvoiceId = result.InvoiceId;
                invoice.Status = "Generated";
                invoice.GeneratedAt = DateTime.UtcNow;
                invoice.RetryCount = attempt;
                transaction.Status = "Invoiced";

                retryLog.Success = true;
                retryLog.HttpStatusCode = 200;
                retryLog.ResponseBody = JsonSerializer.Serialize(result);

                await _invoiceRepo.AddRetryLogAsync(retryLog);
                await _invoiceRepo.UpdateAsync(invoice);
                await _transactionRepo.UpdateAsync(transaction);

                webhookEvent.Status = "Processed";
                webhookEvent.ProcessedAt = DateTime.UtcNow;
                await _webhookRepo.UpdateAsync(webhookEvent);

                await _auditRepo.LogAsync(
                    "InvoiceGenerated",
                    dto.TransactionId,
                    result.InvoiceId,
                    $"Invoice generated successfully on attempt {attempt}",
                    "Info");

                _logger.LogInformation(
                    "Invoice {InvoiceId} generated for transaction {TxId} on attempt {Attempt}",
                    result.InvoiceId, dto.TransactionId, attempt);

                return new WebhookResponseDto
                {
                    Received = true,
                    Message = "Invoice generated successfully",
                    TransactionId = dto.TransactionId
                };
            }
            catch (Exception ex)
            {
                lastException = ex;
                retryLog.Success = false;
                retryLog.ErrorMessage = ex.Message;

                await _invoiceRepo.AddRetryLogAsync(retryLog);

                _logger.LogWarning(
                    ex,
                    "Yalo Cobro attempt {Attempt}/{Max} failed for transaction {TxId}: {Message}",
                    attempt, maxRetries, dto.TransactionId, ex.Message);

                if (attempt < maxRetries)
                    await Task.Delay(TimeSpan.FromSeconds(retryDelaySeconds));
            }
        }

        // 7. All retries exhausted — mark as failed
        invoice.Status = "Failed";
        invoice.ErrorMessage = lastException?.Message;
        invoice.RetryCount = maxRetries;
        transaction.Status = "Failed";

        await _invoiceRepo.UpdateAsync(invoice);
        await _transactionRepo.UpdateAsync(transaction);

        webhookEvent.Status = "Failed";
        webhookEvent.ErrorMessage = lastException?.Message;
        await _webhookRepo.UpdateAsync(webhookEvent);

        await _auditRepo.LogAsync(
            "InvoiceFailed",
            dto.TransactionId,
            null,
            $"All {maxRetries} Yalo Cobro attempts failed. Last error: {lastException?.Message}",
            "Error");

        _logger.LogError(
            lastException,
            "Invoice generation failed after {MaxRetries} attempts for transaction {TxId}",
            maxRetries, dto.TransactionId);

        return new WebhookResponseDto
        {
            Received = true,
            Message = "Invoice generation failed after all retries",
            TransactionId = dto.TransactionId
        };
    }
}
