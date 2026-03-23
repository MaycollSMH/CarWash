using CarWash.Api.Common.Dtos.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarWash.Api.Services.Interfaces;

namespace CarWash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize(Roles = "Admin")]
public class UsersController(IUserService service) : ControllerBase
{
    /// <summary>
    /// Obtiene la lista de todos los usuarios registrados.
    /// </summary>
    /// <returns>Colección de usuarios.</returns>
    /// <response code="200">Retorna la lista de usuarios.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    /// <summary>
    /// Obtiene un usuario específico por su ID.
    /// </summary>
    /// <param name="id">ID del usuario.</param>
    /// <returns>Detalles del usuario.</returns>
    /// <response code="200">Retorna el usuario solicitado.</response>
    /// <response code="404">Si el usuario no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await service.GetByIdAsync(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    /// <summary>
    /// Crea un nuevo usuario en el sistema.
    /// </summary>
    /// <param name="createDto">Datos del usuario a crear.</param>
    /// <returns>El usuario creado.</returns>
    /// <response code="201">Usuario creado exitosamente.</response>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto createDto)
    {
        var created = await service.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Actualiza los datos de un usuario existente.
    /// </summary>
    /// <param name="id">ID del usuario a actualizar.</param>
    /// <param name="updateDto">Nuevos datos del usuario.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Usuario actualizado exitosamente.</response>
    /// <response code="404">Si el usuario no existe.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateUserDto updateDto)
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
    }

    /// <summary>
    /// Elimina un usuario del sistema.
    /// </summary>
    /// <param name="id">ID del usuario a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Usuario eliminado exitosamente.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
