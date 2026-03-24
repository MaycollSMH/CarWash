using CarWash.Api.Common.Dtos.Roles;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CarWash.Api.Tests.Controllers;

public class RolesControllerTests
{
    private readonly Mock<IRoleService> _service = new();

    private RolesController CreateController()
    {
        return new RolesController(_service.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithRoles()
    {
        // Arrange
        var roles = new List<RoleDto>
        {
            new() { Id = 1, Name = "Admin" },
            new() { Id = 2, Name = "User" }
        };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(roles);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedRoles = okResult.Value.Should().BeAssignableTo<IEnumerable<RoleDto>>().Subject;
        returnedRoles.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenRoleDoesNotExist()
    {
        // Arrange
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((RoleDto?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenRoleExists()
    {
        // Arrange
        var role = new RoleDto { Id = 1, Name = "Admin" };
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(role);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedRole = okResult.Value.Should().BeOfType<RoleDto>().Subject;
        returnedRole.Id.Should().Be(1);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_OnSuccess()
    {
        // Arrange
        var createDto = new RoleCreateDto { Id = 3, Name = "NewRole" };
        var createdRole = new RoleDto { Id = 3, Name = "NewRole" };

        _service.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdRole);
        var controller = CreateController();

        // Act
        var result = await controller.Create(createDto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(RolesController.GetById));
        createdResult.RouteValues!["id"].Should().Be(3);
        createdResult.Value.Should().BeEquivalentTo(createdRole);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_OnInvalidOperationException()
    {
        // Arrange
        var createDto = new RoleCreateDto { Id = 3, Name = "NewRole" };
        _service.Setup(s => s.CreateAsync(createDto)).ThrowsAsync(new InvalidOperationException("Duplicate role"));
        var controller = CreateController();

        // Act
        var result = await controller.Create(createDto);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Update_ReturnsNoContent_OnSuccess()
    {
        // Arrange
        var updateDto = new RoleUpdateDto { Name = "UpdatedRole" };
        _service.Setup(s => s.UpdateAsync(1, updateDto)).Returns(Task.CompletedTask);
        var controller = CreateController();

        // Act
        var result = await controller.Update(1, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Update_ReturnsNotFound_OnKeyNotFoundException()
    {
        // Arrange
        var updateDto = new RoleUpdateDto { Name = "UpdatedRole" };
        _service.Setup(s => s.UpdateAsync(99, updateDto)).ThrowsAsync(new KeyNotFoundException());
        var controller = CreateController();

        // Act
        var result = await controller.Update(99, updateDto);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_OnSuccess()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_OnKeyNotFoundException()
    {
        // Arrange
        _service.Setup(s => s.DeleteAsync(99)).ThrowsAsync(new KeyNotFoundException());
        var controller = CreateController();

        // Act
        var result = await controller.Delete(99);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }
}
