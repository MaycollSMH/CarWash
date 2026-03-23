using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Controllers;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Tests.Controllers;

public class InvoicesControllerTests
{
    private readonly Mock<IInvoiceService> _service = new();

    private InvoicesController CreateController()
    {
        return new InvoicesController(_service.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        // Arrange
        var pagedResult = new PagedResultDto<InvoiceDto>
        {
            Items = new List<InvoiceDto> { new() { Id = 1, OrderNumber = "ORD-1" } },
            TotalCount = 1,
            Page = 1,
            PageSize = 20
        };
        _service.Setup(s => s.GetAllAsync(1, 20)).ReturnsAsync(pagedResult);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll(1, 20);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponseDto<PagedResultDto<InvoiceDto>>>().Subject;
        apiResponse.Data!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetById_Found_ReturnsOk()
    {
        // Arrange
        var dto = new InvoiceDto { Id = 1, OrderNumber = "ORD-1" };
        _service.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponseDto<InvoiceDto>>().Subject;
        apiResponse.Data!.OrderNumber.Should().Be("ORD-1");
    }

    [Fact]
    public async Task Retry_Success_ReturnsOk()
    {
        // Arrange
        _service.Setup(s => s.RetryAsync(1)).ReturnsAsync(true);
        var controller = CreateController();

        // Act
        var result = await controller.Retry(1);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponseDto<bool>>().Subject;
        apiResponse.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Retry_Failure_ReturnsBadRequest()
    {
        // Arrange
        _service.Setup(s => s.RetryAsync(1)).ReturnsAsync(false);
        var controller = CreateController();

        // Act
        var result = await controller.Retry(1);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
