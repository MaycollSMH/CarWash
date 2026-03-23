using CarWash.Api.Common.Filters;
using CarWash.Api.Models.DTOs;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuth]
[Authorize]
public class WashProgramsController(IWashProgramService service) : ControllerBase
{
    /// <summary>
    /// Obtiene todos los programas de lavado disponibles.
    /// </summary>
    /// <returns>Lista de programas de lavado.</returns>
    /// <response code="200">Retorna la lista de programas.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<WashProgramDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<WashProgramDto>>> GetAll()
    {
        var programs = await service.GetAllAsync();
        return Ok(programs);
    }

    /// <summary>
    /// Obtiene un programa de lavado por su ID interno.
    /// </summary>
    /// <param name="id">ID numérico del programa.</param>
    /// <returns>Detalles del programa.</returns>
    /// <response code="200">Retorna el programa solicitado.</response>
    /// <response code="404">Si no existe un programa con ese ID.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WashProgramDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WashProgramDto>> GetById(int id)
    {
        var program = await service.GetByIdAsync(id);
        if (program == null) return NotFound();
        return Ok(program);
    }

    /// <summary>
    /// Obtiene un programa de lavado por su código de programa (ej: PRG-01).
    /// </summary>
    /// <param name="programId">Código del programa.</param>
    /// <returns>Detalles del programa.</returns>
    /// <response code="200">Retorna el programa solicitado.</response>
    /// <response code="404">Si no existe un programa con ese código.</response>
    [HttpGet("programId/{programId}")]
    [ProducesResponseType(typeof(WashProgramDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WashProgramDto>> GetByProgramId(string programId)
    {
        var program = await service.GetByProgramIdAsync(programId);
        if (program == null) return NotFound();
        return Ok(program);
    }

    /// <summary>
    /// Crea un nuevo programa de lavado.
    /// </summary>
    /// <param name="createDto">Datos para el nuevo programa.</param>
    /// <returns>El programa creado.</returns>
    /// <response code="201">Programa creado exitosamente.</response>
    /// <response code="400">Si los datos son inválidos o el código ya existe.</response>
    [HttpPost]
    [ProducesResponseType(typeof(WashProgramDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WashProgramDto>> Create(CreateWashProgramDto createDto)
    {
        try
        {
            var created = await service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Actualiza un programa de lavado existente.
    /// </summary>
    /// <param name="id">ID interno del programa.</param>
    /// <param name="updateDto">Nuevos datos del programa.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Actualización exitosa.</response>
    /// <response code="400">Si los datos son inválidos.</response>
    /// <response code="404">Si el programa no existe.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CreateWashProgramDto updateDto)
    {
        try
        {
            await service.UpdateAsync(id, updateDto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Elimina físicamente un programa de lavado.
    /// </summary>
    /// <param name="id">ID interno del programa.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Eliminación exitosa.</response>
    /// <response code="404">Si el programa no existe.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
