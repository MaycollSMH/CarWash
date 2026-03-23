using CarWash.Api.Common.Dtos.Shared;
using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Common.Filters;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

/// <summary>
/// Provides read access to CarWash transactions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiKeyAuth]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsController(ITransactionService service) => _service = service;

    /// <summary>
    /// Consulta el listado histórico de transacciones con soporte para filtros y paginación.
    /// </summary>
    /// <param name="filter">Parámetros de filtrado (Estado, Máquina, Fechas) y paginación.</param>
    /// <returns>Resultado paginado de transacciones envuelto en ApiResponseDto.</returns>
    /// <response code="200">Retorna la lista paginada de transacciones.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PagedResultDto<TransactionDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponseDto<PagedResultDto<TransactionDto>>>> GetAll(
        [FromQuery] TransactionFilterDto filter)
    {
        var result = await _service.GetAllAsync(filter);
        return Ok(ApiResponseDto<PagedResultDto<TransactionDto>>.Ok(result));
    }

    /// <summary>
    /// Obtiene los detalles de una única transacción por su ID interno.
    /// </summary>
    /// <param name="id">ID interno correlativo.</param>
    /// <returns>Detalles de la transacción.</returns>
    /// <response code="200">Retorna la transacción solicitada.</response>
    /// <response code="404">Si la transacción no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponseDto<TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<TransactionDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponseDto<TransactionDto>>> GetById(int id)
    {
        var t = await _service.GetByIdAsync(id);
        if (t == null)
            return NotFound(ApiResponseDto<TransactionDto>.Fail("Transaction not found"));

        return Ok(ApiResponseDto<TransactionDto>.Ok(t));
    }

    /// <summary>
    /// Busca una transacción por el identificador original de AWOARA.
    /// </summary>
    /// <param name="transactionId">ID de transacción externo (ej: TX-AWO-NNN).</param>
    /// <returns>Detalles de la transacción vinculada.</returns>
    /// <response code="200">Retorna la transacción vinculada.</response>
    /// <response code="404">Si el identificador no existe en el middleware.</response>
    [HttpGet("awoara/{transactionId}")]
    [ProducesResponseType(typeof(ApiResponseDto<TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<TransactionDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponseDto<TransactionDto>>> GetByAwoaraId(string transactionId)
    {
        var t = await _service.GetByAwoaraIdAsync(transactionId);
        if (t == null)
            return NotFound(ApiResponseDto<TransactionDto>.Fail("Transaction not found"));

        return Ok(ApiResponseDto<TransactionDto>.Ok(t));
    }
}
