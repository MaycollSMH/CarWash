using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Common.Dtos.Auth;

/// <summary>
/// DTO para el registro de nuevos usuarios.
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// Nombre de usuario único.
    /// </summary>
    /// <example>m.perez</example>
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico institucional.
    /// </summary>
    /// <example>m.perez@carwash.com</example>
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña (mínimo 6 caracteres).
    /// </summary>
    /// <example>CarWash2024!</example>
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
