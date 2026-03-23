using CarWash.Api.Models.DTOs;
using CarWash.Api.Repositories.Interfaces;
using CarWash.Api.Services;

namespace CarWash.Api.Tests.Services;

public class WashProgramServiceTests
{
    private readonly Mock<IWashProgramRepository> _repository = new();

    private WashProgramService CreateService()
    {
        return new WashProgramService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        // Arrange
        var programs = new List<WashProgram>
        {
            new() { Id = 1, ProgramId = "P1", Name = "N1", Price = 100 },
            new() { Id = 2, ProgramId = "P2", Name = "N2", Price = 200 }
        };
        _repository.Setup(r => r.GetAllAsync()).ReturnsAsync(programs);

        var service = CreateService();

        // Act
        var result = await service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().ProgramId.Should().Be("P1");
        result.Last().Price.Should().Be(200);
    }

    [Fact]
    public async Task CreateAsync_ValidData_CallsAdd()
    {
        // Arrange
        var createDto = new CreateWashProgramDto
        {
            ProgramId = "NEW-PRG",
            Name = "New Program",
            Price = 150,
            Currency = "HNL"
        };
        _repository.Setup(r => r.ExistsByProgramIdAsync("NEW-PRG")).ReturnsAsync(false);
        _repository.Setup(r => r.AddAsync(It.IsAny<WashProgram>()))
            .ReturnsAsync(new WashProgram { Id = 5, ProgramId = "NEW-PRG" });

        var service = CreateService();

        // Act
        var result = await service.CreateAsync(createDto);

        // Assert
        result.Id.Should().Be(5);
        _repository.Verify(r => r.AddAsync(It.Is<WashProgram>(p => p.ProgramId == "NEW-PRG")), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateId_ThrowsException()
    {
        // Arrange
        _repository.Setup(r => r.ExistsByProgramIdAsync("DUP")).ReturnsAsync(true);
        var service = CreateService();
        var dto = new CreateWashProgramDto { ProgramId = "DUP" };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ValidId_CallsUpdate()
    {
        // Arrange
        var existing = new WashProgram { Id = 1, ProgramId = "P1" };
        var updateDto = new CreateWashProgramDto { ProgramId = "P1", Name = "Updated" };
        
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repository.Setup(r => r.UpdateAsync(It.IsAny<WashProgram>())).Returns(Task.CompletedTask);

        var service = CreateService();

        // Act
        await service.UpdateAsync(1, updateDto);

        // Assert
        _repository.Verify(r => r.UpdateAsync(It.Is<WashProgram>(p => p.Name == "Updated")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ChangingToExistingId_ThrowsException()
    {
        // Arrange
        var existing = new WashProgram { Id = 1, ProgramId = "P1" };
        var updateDto = new CreateWashProgramDto { ProgramId = "P2", Name = "N" }; // Changing P1 to P2
        
        _repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repository.Setup(r => r.ExistsByProgramIdAsync("P2")).ReturnsAsync(true);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(1, updateDto));
    }
}
