using CarWash.Api.Common.Dtos.Users;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userService = new();

    private UsersController CreateController()
    {
        return new UsersController(_userService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsUsers()
    {
        // Arrange
        var users = new List<UserDto>
        {
            new() { Id = 1, Username = "user1", Email = "u1@test.com" },
            new() { Id = 2, Username = "user2", Email = "u2@test.com" }
        };
        _userService.Setup(s => s.GetAllAsync()).ReturnsAsync(users);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(users);
    }

    [Fact]
    public async Task GetById_ValidId_ReturnsUser()
    {
        // Arrange
        var user = new UserDto { Id = 1, Username = "testuser" };
        _userService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(user);

        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(user);
    }

    [Fact]
    public async Task GetById_InvalidId_ReturnsNotFound()
    {
        // Arrange
        _userService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((UserDto?)null);

        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Create_ValidData_ReturnsCreated()
    {
        // Arrange
        var createDto = new CreateUserDto { Username = "newuser", Email = "new@test.com", Password = "Pwd", RoleId = 1 };
        var createdUser = new UserDto { Id = 10, Username = "newuser" };
        _userService.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdUser);

        var controller = CreateController();

        // Act
        var result = await controller.Create(createDto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.Value.Should().Be(createdUser);
        createdResult.ActionName.Should().Be(nameof(UsersController.GetById));
    }

    [Fact]
    public async Task Update_ValidId_ReturnsNoContent()
    {
        // Arrange
        var updateDto = new UpdateUserDto { Email = "updated@test.com" };
        _userService.Setup(s => s.UpdateAsync(1, updateDto)).Returns(Task.CompletedTask);

        var controller = CreateController();

        // Act
        var result = await controller.Update(1, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        // Arrange
        _userService.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

        var controller = CreateController();

        // Act
        var result = await controller.Delete(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }
}
