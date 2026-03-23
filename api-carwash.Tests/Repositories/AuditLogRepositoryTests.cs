using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class AuditLogRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task LogAsync_PersistsAuditEntry()
    {
        // Arrange
        var repo = new AuditLogRepository(Context);

        // Act
        await repo.LogAsync("TestEvent", "T1", "I1", "Details", "Warning");

        // Assert
        Context.AuditLogs.Should().Contain(l => l.EventType == "TestEvent" && l.Level == "Warning");
    }
}
