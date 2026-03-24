using CarWash.Api.Common.Dtos.Roles;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;
using FluentAssertions;
using Moq;

namespace CarWash.Api.Tests.Services;

public class RoleServiceTests
{
    private readonly Mock<IRoleRepository> _repository = new();

    private RoleService CreateService()
    {
        return new RoleService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        // Arrange
        var roles = new List<Role>
        {
            new() { Id = 1, Name = "Admin" },
            new() { Id = 2, Name = "Operador" }
        };
        _repository.Setup(r => r.GetAllAsync()).ReturnsAsync(roles);

        var service = CreateService();

        // Act
        var result = await service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().Name.Should().Be("Admin");
        result.Last().Id.Should().Be(2);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedDto_WhenExists()
    {
        // Arrange
        var role = new Role { Id = 5, Name = "Supervisor" };
        _repository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(role);

        var service = CreateService();

        // Act
        var result = await service.GetByIdAsync(5);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Supervisor");
    }

    [Fact]
    public async Task CreateAsync_ValidData_CallsAdd()
    {
        // Arrange
        var createDto = new RoleCreateDto { Id = 10, Name = "NewRole" };
        _repository.Setup(r => r.ExistsAsync(10)).ReturnsAsync(false);
        _repository.Setup(r => r.GetByNameAsync("NewRole")).ReturnsAsync((Role?)null);
        _repository.Setup(r => r.AddAsync(It.IsAny<Role>())).Returns(Task.CompletedTask);

        var service = CreateService();

        // Act
        var result = await service.CreateAsync(createDto);

        // Assert
        result.Id.Should().Be(10);
        result.Name.Should().Be("NewRole");
        _repository.Verify(r => r.AddAsync(It.Is<Role>(role => role.Id == 10 && role.Name == "NewRole")), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateId_ThrowsException()
    {
        // Arrange
        var createDto = new RoleCreateDto { Id = 10, Name = "NewRole" };
        _repository.Setup(r => r.ExistsAsync(10)).ReturnsAsync(true);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(createDto));
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsException()
    {
        // Arrange
        var createDto = new RoleCreateDto { Id = 10, Name = "ExistingRole" };
        _repository.Setup(r => r.ExistsAsync(10)).ReturnsAsync(false);
        _repository.Setup(r => r.GetByNameAsync("ExistingRole")).ReturnsAsync(new Role { Id = 5, Name = "ExistingRole" });

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(createDto));
    }

    [Fact]
    public async Task UpdateAsync_ValidId_CallsUpdate()
    {
        // Arrange
        var existingRole = new Role { Id = 20, Name = "OldName" };
        var updateDto = new RoleUpdateDto { Name = "NewName" };

        _repository.Setup(r => r.GetByIdAsync(20)).ReturnsAsync(existingRole);
        _repository.Setup(r => r.GetByNameAsync("NewName")).ReturnsAsync((Role?)null);
        _repository.Setup(r => r.UpdateAsync(It.IsAny<Role>())).Returns(Task.CompletedTask);

        var service = CreateService();

        // Act
        await service.UpdateAsync(20, updateDto);

        // Assert
        _repository.Verify(r => r.UpdateAsync(It.Is<Role>(role => role.Name == "NewName")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DuplicateName_ThrowsException()
    {
        // Arrange
        var existingRole = new Role { Id = 20, Name = "OldName" };
        var updateDto = new RoleUpdateDto { Name = "OtherRole" };
        var otherRole = new Role { Id = 30, Name = "OtherRole" };

        _repository.Setup(r => r.GetByIdAsync(20)).ReturnsAsync(existingRole);
        _repository.Setup(r => r.GetByNameAsync("OtherRole")).ReturnsAsync(otherRole);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(20, updateDto));
    }

    [Fact]
    public async Task DeleteAsync_ValidId_CallsDelete()
    {
        // Arrange
        var role = new Role { Id = 40, Name = "ToDelete" };
        _repository.Setup(r => r.GetByIdAsync(40)).ReturnsAsync(role);
        _repository.Setup(r => r.DeleteAsync(It.IsAny<Role>())).Returns(Task.CompletedTask);

        var service = CreateService();

        // Act
        await service.DeleteAsync(40);

        // Assert
        _repository.Verify(r => r.DeleteAsync(role), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_InvalidId_ThrowsException()
    {
        // Arrange
        _repository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Role?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DeleteAsync(99));
    }
}
