using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Tests.Repositories;

/// <summary>
/// Base class for repository tests using an in-memory EF Core database.
/// Each test class gets an isolated database instance.
/// </summary>
public abstract class RepositoryTestBase : IDisposable
{
    protected readonly ApplicationDbContext Context;

    protected RepositoryTestBase()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        Context.Dispose();
    }
}
