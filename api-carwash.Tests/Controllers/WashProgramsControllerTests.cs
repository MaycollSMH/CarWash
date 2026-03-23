using CarWash.Api.Controllers;
using CarWash.Api.Models.DTOs;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Tests.Controllers;

public class WashProgramsControllerTests
{
    private readonly Mock<IWashProgramService> _service = new();

    private WashProgramsController CreateController()
    {
        return new WashProgramsController(_service.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPrograms()
    {
        // Arrange
        var programs = new List<WashProgramDto>
        {
            new() { Id = 1, ProgramId = "P1", Name = "Prog 1" },
            new() { Id = 2, ProgramId = "P2", Name = "Prog 2" }
        };
        _service.Setup(s => s.GetAllAsync()).ReturnsAsync(programs);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(programs);
    }

    [Fact]
    public async Task GetById_Found_ReturnsOk()
    {
        // Arrange
        var program = new WashProgramDto { Id = 1, ProgramId = "P1" };
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(program);

        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(program);
    }

    [Fact]
    public async Task GetById_NotFound_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((WashProgramDto?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Create_Valid_ReturnsCreated()
    {
        // Arrange
        var dto = new CreateWashProgramDto { ProgramId = "NEW", Name = "New", Price = 100 };
        var created = new WashProgramDto { Id = 10, ProgramId = "NEW" };
        _service.Setup(s => s.CreateAsync(dto)).ReturnsAsync(created);

        var controller = CreateController();

        // Act
        var result = await controller.Create(dto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.Value.Should().Be(created);
        createdResult.ActionName.Should().Be(nameof(WashProgramsController.GetById));
    }

    [Fact]
    public async Task Create_Duplicate_ReturnsBadRequest()
    {
        // Arrange
        var dto = new CreateWashProgramDto { ProgramId = "DUP" };
        _service.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new InvalidOperationException("Exists"));

        var controller = CreateController();

        // Act
        var result = await controller.Create(dto);

        // Assert
        var badResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badResult.Value.Should().Be("Exists");
    }
}
