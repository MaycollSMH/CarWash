using CarWash.Api.Models;
using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class WebhookEventRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task AddAsync_PersistsEvent()
    {
        // Arrange
        var repo = new WebhookEventRepository(Context);
        var evt = new WebhookEvent 
        { 
            TransactionId = "T1", 
            EventType = "P.S", 
            MachineId = "M1", 
            Signature = "S", 
            RawPayload = "{}" 
        };

        // Act
        await repo.AddAsync(evt);

        // Assert
        evt.Id.Should().BeGreaterThan(0);
        Context.WebhookEvents.Should().Contain(e => e.TransactionId == "T1");
    }

    [Fact]
    public async Task GetByTransactionIdAsync_ReturnsCorrectEvent()
    {
        // Arrange
        var repo = new WebhookEventRepository(Context);
        await repo.AddAsync(new WebhookEvent { TransactionId = "FIND-T", EventType = "E", MachineId = "M", Signature = "S", RawPayload = "{}" });

        // Act
        var found = await repo.GetByTransactionIdAsync("FIND-T");

        // Assert
        found.Should().NotBeNull();
        found!.TransactionId.Should().Be("FIND-T");
    }
}
