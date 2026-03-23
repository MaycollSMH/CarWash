using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Common.Dtos.Users;

/// <summary>
/// Datos para la creación de un nuevo usuario.
/// </summary>
public class CreateUserDto
{
    /// <summary>
    /// Nombre de usuario único.
    /// </summary>
    /// <example>j.doe</example>
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico único.
    /// </summary>
    /// <example>j.doe@carwash.com</example>
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña (mínimo 6 caracteres).
    /// </summary>
    /// <example>Password123!</example>
    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// ID del rol (0: Admin, 1: Usuario).
    /// </summary>
    /// <example>1</example>
    [Range(0, 1)] 
    public int RoleId { get; set; } = 1;
}
