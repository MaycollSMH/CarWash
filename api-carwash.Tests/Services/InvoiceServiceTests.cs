using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;
using Microsoft.Extensions.Logging;

namespace CarWash.Api.Tests.Services;

public class InvoiceServiceTests
{
    private readonly Mock<IInvoiceRepository> _repo = new();
    private readonly Mock<ILogger<InvoiceService>> _logger = new();

    private InvoiceService CreateService()
    {
        return new InvoiceService(_repo.Object, _logger.Object);
    }

    [Fact]
    public async Task RetryAsync_NotFound_ReturnsFalse()
    {
        // Arrange
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Invoice?)null);
        var service = CreateService();

        // Act
        var result = await service.RetryAsync(1);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task RetryAsync_NotFailedStatus_ReturnsFalse()
    {
        // Arrange
        var invoice = new Invoice { Id = 1, Status = "Sent" };
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);
        var service = CreateService();

        // Act
        var result = await service.RetryAsync(1);

        // Assert
        result.Should().BeFalse();
        invoice.Status.Should().Be("Sent");
    }

    [Fact]
    public async Task RetryAsync_FailedStatus_ResetsToPendingAndReturnsTrue()
    {
        // Arrange
        var invoice = new Invoice { Id = 1, Status = "Failed", ErrorMessage = "Error" };
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);
        var service = CreateService();

        // Act
        var result = await service.RetryAsync(1);

        // Assert
        result.Should().BeTrue();
        invoice.Status.Should().Be("Pending");
        invoice.ErrorMessage.Should().BeNull();
        _repo.Verify(r => r.UpdateAsync(invoice), Times.Once);
    }
}
