using CarWash.Api.Models;
using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class WashProgramRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task AddAsync_PersistsProgram()
    {
        // Arrange
        var repo = new WashProgramRepository(Context);
        var program = new WashProgram
        {
            ProgramId = "PRG-01",
            Name = "Basic Wash",
            Price = 100m,
            Currency = "HNL",
            CreatedAt = DateTime.UtcNow
        };

        // Act
        await repo.AddAsync(program);

        // Assert
        program.Id.Should().BeGreaterThan(0);
        Context.WashPrograms.Should().Contain(w => w.ProgramId == "PRG-01");
    }

    [Fact]
    public async Task GetByProgramIdAsync_ReturnsCorrectProgram()
    {
        // Arrange
        var repo = new WashProgramRepository(Context);
        await repo.AddAsync(new WashProgram { ProgramId = "FIND-ME", Name = "N", Price = 50 });

        // Act
        var found = await repo.GetByProgramIdAsync("FIND-ME");

        // Assert
        found.Should().NotBeNull();
        found!.Name.Should().Be("N");
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndUpdatedAt()
    {
        // Arrange
        var repo = new WashProgramRepository(Context);
        var program = new WashProgram { ProgramId = "UPD", Name = "Old", Price = 10, CreatedAt = DateTime.UtcNow.AddDays(-1) };
        await repo.AddAsync(program);
        
        // Detach to avoid tracking issues during update test if necessary, 
        // but since we keep the same instance it might be fine.
        
        program.Name = "New Name";
        
        // Act
        await repo.UpdateAsync(program);

        // Assert
        var updated = await repo.GetByIdAsync(program.Id);
        updated!.Name.Should().Be("New Name");
        updated.UpdatedAt.Should().NotBeNull();
        updated.CreatedAt.Should().Be(program.CreatedAt); // Should not change
    }

    [Fact]
    public async Task ExistsByProgramIdAsync_ReturnsTrue_WhenExists()
    {
        // Arrange
        var repo = new WashProgramRepository(Context);
        await repo.AddAsync(new WashProgram { ProgramId = "EXISTS", Name = "N", Price = 10 });

        // Act
        var result = await repo.ExistsByProgramIdAsync("EXISTS");

        // Assert
        result.Should().BeTrue();
    }
}
