using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Tests.Controllers;

public class TransactionsControllerTests
{
    private readonly Mock<ITransactionService> _service = new();

    private TransactionsController CreateController()
    {
        return new TransactionsController(_service.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        // Arrange
        var pagedResult = new PagedResultDto<TransactionDto>
        {
            Items = new List<TransactionDto> { new() { Id = 1, AwoaraTransactionId = "T1" } },
            TotalCount = 1,
            Page = 1,
            PageSize = 20
        };
        _service.Setup(s => s.GetAllAsync(It.IsAny<TransactionFilterDto>())).ReturnsAsync(pagedResult);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll(new TransactionFilterDto());

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponseDto<PagedResultDto<TransactionDto>>>().Subject;
        apiResponse.Success.Should().BeTrue();
        apiResponse.Data!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetById_Found_ReturnsOk()
    {
        // Arrange
        var dto = new TransactionDto { Id = 1, AwoaraTransactionId = "T1" };
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponseDto<TransactionDto>>().Subject;
        apiResponse.Data!.AwoaraTransactionId.Should().Be("T1");
    }

    [Fact]
    public async Task GetById_NotFound_ReturnsNotFound()
    {
        // Arrange
        _service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((TransactionDto?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        var nfResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var apiResponse = nfResult.Value.Should().BeOfType<ApiResponseDto<TransactionDto>>().Subject;
        apiResponse.Success.Should().BeFalse();
    }
}
