using CarWash.Api.Common.Dtos.Users;
using CarWash.Api.Models;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;

namespace CarWash.Api.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();

    private UserService CreateService()
    {
        return new UserService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        // Arrange
        var users = new List<User>
        {
            new() { Id = 1, Username = "u1", Role = new Role { Name = "Admin" } },
            new() { Id = 2, Username = "u2", Role = new Role { Name = "User" } }
        };
        _repository.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        var service = CreateService();

        // Act
        var result = await service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().RoleName.Should().Be("Admin");
    }

    [Fact]
    public async Task CreateAsync_HashesPasswordAndCallsRepository()
    {
        // Arrange
        var dto = new CreateUserDto 
        { 
            Username = "new", 
            Email = "new@test.com", 
            Password = "SecretPassword!",
            RoleId = 1
        };

        User? capturedUser = null;
        _repository.Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u)
            .Returns(Task.CompletedTask);

        // Mock the second call to GetByIdAsync to simulate data refresh
        _repository.Setup(r => r.GetByIdAsync(0))
            .ReturnsAsync(new User { Id = 10, Username = "new", Role = new Role { Name = "User" } });

        var service = CreateService();

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        capturedUser.Should().NotBeNull();
        capturedUser!.Username.Should().Be("new");
        capturedUser.PasswordHash.Should().NotBe("SecretPassword!"); // Should be hashed
        
        result.Id.Should().Be(10);
        result.RoleName.Should().Be("User");
    }

    [Fact]
    public async Task UpdateAsync_Found_CallsUpdate()
    {
        // Arrange
        var existing = new User { Id = 1, Username = "old" };
        var update = new UpdateUserDto { Email = "new@test.com" };
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        var service = CreateService();

        // Act
        await service.UpdateAsync(1, update);

        // Assert
        _repository.Verify(r => r.UpdateAsync(It.Is<User>(u => u.Email == "new@test.com")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NotFound_ThrowsException()
    {
        // Arrange
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((User?)null);
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.UpdateAsync(1, new UpdateUserDto()));
    }
}
