using CarWash.Api.Common.Dtos.Roles;
using CarWash.Api.Common.Filters;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarWash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKeyAuth]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleService _service;

    public RolesController(IRoleService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene la lista de todos los roles.
    /// </summary>
    /// <returns>Colección de roles.</returns>
    /// <response code="200">Retorna la lista de roles.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RoleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    /// <summary>
    /// Obtiene un rol específico por su ID.
    /// </summary>
    /// <param name="id">ID del rol.</param>
    /// <returns>Detalles del rol.</returns>
    /// <response code="200">Retorna el rol solicitado.</response>
    /// <response code="404">Si el rol no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RoleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleDto>> GetById(int id)
    {
        var role = await _service.GetByIdAsync(id);
        if (role == null) return NotFound();
        return Ok(role);
    }

    /// <summary>
    /// Crea un nuevo rol.
    /// </summary>
    /// <param name="createDto">Datos del rol a crear.</param>
    /// <returns>El rol creado.</returns>
    /// <response code="201">Rol creado exitosamente.</response>
    /// <response code="400">Si el ID o nombre del rol ya existen.</response>
    [HttpPost]
    [ProducesResponseType(typeof(RoleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RoleDto>> Create(RoleCreateDto createDto)
    {
        try
        {
            var created = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un rol existente.
    /// </summary>
    /// <param name="id">ID del rol a actualizar.</param>
    /// <param name="updateDto">Nuevos datos del rol.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Rol actualizado exitosamente.</response>
    /// <response code="404">Si el rol no existe.</response>
    /// <response code="400">Si el nombre del rol ya existe en otro registro.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, RoleUpdateDto updateDto)
    {
        try
        {
            await _service.UpdateAsync(id, updateDto);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Elimina un rol.
    /// </summary>
    /// <param name="id">ID del rol a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Rol eliminado exitosamente.</response>
    /// <response code="404">Si el rol no existe.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
