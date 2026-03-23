using CarWash.Api.Models;
using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class InvoiceRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task AddAsync_PersistsInvoice()
    {
        // Arrange
        var repo = new InvoiceRepository(Context);
        var invoice = new Invoice
        {
            OrderNumber = "ORD-001",
            AwoaraTransactionId = "T1",
            Total = 100,
            Currency = "HNL",
            Status = "Pending"
        };

        // Act
        await repo.AddAsync(invoice);

        // Assert
        invoice.Id.Should().BeGreaterThan(0);
        Context.Invoices.Should().Contain(i => i.OrderNumber == "ORD-001");
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsCorrectPage()
    {
        // Arrange
        var repo = new InvoiceRepository(Context);
        Context.Invoices.AddRange(
            new Invoice { OrderNumber = "O1", AwoaraTransactionId = "T1", CreatedAt = DateTime.UtcNow.AddMinutes(-5) },
            new Invoice { OrderNumber = "O2", AwoaraTransactionId = "T2", CreatedAt = DateTime.UtcNow }
        );
        await Context.SaveChangesAsync();

        // Act
        var (items, total) = await repo.GetPagedAsync(1, 1);

        // Assert
        total.Should().Be(2);
        items.Should().HaveCount(1);
        items.First().OrderNumber.Should().Be("O2"); // Descending by CreatedAt
    }

    [Fact]
    public async Task AddRetryLogAsync_PersistsLog()
    {
        // Arrange
        var repo = new InvoiceRepository(Context);
        var invoice = new Invoice { OrderNumber = "O1", AwoaraTransactionId = "T1" };
        Context.Invoices.Add(invoice);
        await Context.SaveChangesAsync();

        var log = new RetryLog
        {
            InvoiceId = invoice.Id,
            ErrorMessage = "Retry failed",
            ResponseBody = "{}",
            AttemptedAt = DateTime.UtcNow
        };

        // Act
        await repo.AddRetryLogAsync(log);

        // Assert
        log.Id.Should().BeGreaterThan(0);
        Context.RetryLogs.Should().Contain(l => l.ErrorMessage == "Retry failed");
    }
}
