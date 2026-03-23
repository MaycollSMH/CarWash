using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Common.Filters;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

/// <summary>
/// Provides access to Yalo Cobro invoices and retry operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiKeyAuth]
[Authorize]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;

    public InvoicesController(IInvoiceService service) => _service = service;

    /// <summary>
    /// Obtiene la lista de facturas generadas o pendientes de envío.
    /// </summary>
    /// <param name="page">Número de página (default: 1).</param>
    /// <param name="pageSize">Registros por página (default: 20).</param>
    /// <returns>Lista pagidada de facturas.</returns>
    /// <response code="200">Retorna la página de facturas solicitada.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<InvoiceDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<InvoiceDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _service.GetAllAsync(page, pageSize);
        return Ok(ApiResponseDto<PagedResultDto<InvoiceDto>>.Ok(result));
    }

    /// <summary>
    /// Obtiene el detalle de una factura por su ID interno.
    /// </summary>
    /// <param name="id">ID interno de la factura.</param>
    /// <returns>Cuerpo detallado de la factura.</returns>
    /// <response code="200">Retorna la factura solicitada.</response>
    /// <response code="404">Si la factura no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<InvoiceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<InvoiceDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponseDto<InvoiceDto>>> GetById(int id)
    {
        var inv = await _service.GetByIdAsync(id);
        if (inv == null)
            return NotFound(ApiResponseDto<InvoiceDto>.Fail("Invoice not found"));

        return Ok(ApiResponseDto<InvoiceDto>.Ok(inv));
    }

    /// <summary>
    /// Reintenta el envío de una factura que falló anteriormente en Yalo Cobro.
    /// Solo se permiten reintentos para facturas en estado 'Failed'.
    /// </summary>
    /// <param name="id">ID interno de la factura a reintentar.</param>
    /// <returns>Resultado del reintento.</returns>
    /// <response code="200">Si la factura fue puesta nuevamente en cola de envío.</response>
    /// <response code="400">Si la factura no existe o no tiene el estado habilitado para reintento.</response>
    [HttpPost("{id:int}/retry")]
    [ProducesResponseType(typeof(ApiResponseDto<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Retry(int id)
    {
        var success = await _service.RetryAsync(id);
        if (!success)
            return BadRequest(ApiResponseDto<bool>.Fail("Cannot retry this invoice. It may not exist or may not be in 'Failed' status."));

        return Ok(ApiResponseDto<bool>.Ok(true, "Invoice reset to Pending for retry"));
    }
}
