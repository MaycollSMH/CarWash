using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;

namespace CarWash.Api.Tests.Services;

public class TransactionServiceTests
{
    private readonly Mock<ITransactionRepository> _repo = new();

    private TransactionService CreateService()
    {
        return new TransactionService(_repo.Object);
    }

    [Fact]
    public async Task GetAllAsync_CallsRepoAndMapsToDto()
    {
        // Arrange
        var transactions = new List<Transaction>
        {
            new() { Id = 1, AwoaraTransactionId = "T1", Amount = 100, Status = "Invoiced" }
        };
        _repo.Setup(r => r.GetPagedAsync(It.IsAny<TransactionFilterDto>()))
            .ReturnsAsync((transactions, 1));

        var service = CreateService();

        // Act
        var result = await service.GetAllAsync(new TransactionFilterDto());

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().AwoaraTransactionId.Should().Be("T1");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_Found_MapsToDto()
    {
        // Arrange
        var t = new Transaction { Id = 1, AwoaraTransactionId = "T1", Invoice = new Invoice { Id = 5, Status = "Generated" } };
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(t);

        var service = CreateService();

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.AwoaraTransactionId.Should().Be("T1");
        result.Invoice.Should().NotBeNull();
        result.Invoice!.Id.Should().Be(5);
    }
}
