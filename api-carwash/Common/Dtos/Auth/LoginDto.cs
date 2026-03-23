using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Common.Dtos.Auth;

/// <summary>
/// DTO para el inicio de sesión.
/// </summary>
public class LoginDto
{
    /// <summary>
    /// Nombre de usuario o correo electrónico.
    /// </summary>
    /// <example>admin</example>
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña del usuario.
    /// </summary>
    /// <example>Admin123!</example>
    [Required]
    public string Password { get; set; } = string.Empty;
}
