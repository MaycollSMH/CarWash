using CarWash.Api.Models;
using CarWash.Api.Repositories;
using CarWash.Api.Tests.Repositories;
using FluentAssertions;

namespace CarWash.Api.Tests.Repositories;

public class RoleRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetAllAsync_ReturnsAllRoles()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        await repo.AddAsync(new Role { Id = 1, Name = "Admin" });
        await repo.AddAsync(new Role { Id = 2, Name = "User" });

        // Act
        var roles = await repo.GetAllAsync();

        // Assert
        roles.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectRole_WhenExists()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        await repo.AddAsync(new Role { Id = 10, Name = "Manager" });

        // Act
        var role = await repo.GetByIdAsync(10);

        // Assert
        role.Should().NotBeNull();
        role!.Name.Should().Be("Manager");
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsCorrectRole_WhenExists()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        await repo.AddAsync(new Role { Id = 20, Name = "Operator" });

        // Act
        var role = await repo.GetByNameAsync("Operator");

        // Assert
        role.Should().NotBeNull();
        role!.Id.Should().Be(20);
    }

    [Fact]
    public async Task AddAsync_PersistsRole()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        var role = new Role { Id = 30, Name = "Supervisor" };

        // Act
        await repo.AddAsync(role);

        // Assert
        Context.Roles.Should().Contain(r => r.Id == 30 && r.Name == "Supervisor");
    }

    [Fact]
    public async Task UpdateAsync_UpdatesRole()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        var role = new Role { Id = 40, Name = "OldName" };
        await repo.AddAsync(role);

        role.Name = "NewName";

        // Act
        await repo.UpdateAsync(role);

        // Assert
        var updated = await repo.GetByIdAsync(40);
        updated!.Name.Should().Be("NewName");
    }

    [Fact]
    public async Task DeleteAsync_RemovesRole()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        var role = new Role { Id = 50, Name = "ToRemove" };
        await repo.AddAsync(role);

        // Act
        await repo.DeleteAsync(role);

        // Assert
        var deleted = await repo.GetByIdAsync(50);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrue_WhenExists()
    {
        // Arrange
        var repo = new RoleRepository(Context);
        await repo.AddAsync(new Role { Id = 60, Name = "Existing" });

        // Act
        var exists = await repo.ExistsAsync(60);

        // Assert
        exists.Should().BeTrue();
    }
}
