using CarWash.Api.Common.Dtos.Auth;
using CarWash.Api.Data;
using CarWash.Api.Models;
using CarWash.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ApplicationDbContext context, ITokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    /// <summary>
    /// Autentica un usuario y devuelve un token JWT.
    /// </summary>
    /// <param name="loginDto">Credenciales de acceso (Username/Email y Password).</param>
    /// <returns>Detalles del usuario y token de acceso.</returns>
    /// <response code="200">Retorna el token JWT exitosamente.</response>
    /// <response code="401">Si las credenciales son inválidas.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginDto loginDto)
    {
        var user = await context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == loginDto.UsernameOrEmail || u.Email == loginDto.UsernameOrEmail);

        if (user == null) return Unauthorized("Invalid username or password");

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid username or password");

        return Ok(new LoginResponseDto
        {
            Username = user.Username,
            Token = tokenService.CreateToken(user),
            Role = user.Role?.Name ?? "Usuario",
            Expiration = DateTime.UtcNow.AddMinutes(60)
        });
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema.
    /// </summary>
    /// <remarks>
    /// El primer usuario registrado obtendrá automáticamente el rol de Admin (0).
    /// </remarks>
    /// <param name="registerDto">Datos del nuevo usuario.</param>
    /// <returns>Mensaje de éxito.</returns>
    /// <response code="200">Usuario registrado exitosamente.</response>
    /// <response code="400">Si el nombre de usuario o email ya existen.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<string>> Register(RegisterDto registerDto)
    {
        if (await context.Users.AnyAsync(u => u.Username == registerDto.Username))
            return BadRequest("Username already exists");

        if (await context.Users.AnyAsync(u => u.Email == registerDto.Email))
            return BadRequest("Email already exists");

        // Por defecto, asignar rol de Admin (0) si no hay usuarios, sino Usuario (1)
        var hasUsers = await context.Users.AnyAsync();
        var roleId = hasUsers ? 1 : 0;

        var user = new User
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            RoleId = roleId
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Ok("User registered successfully");
    }
}
