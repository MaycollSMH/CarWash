using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Common.Dtos.Users;

/// <summary>
/// Datos opcionales para actualizar un usuario existente.
/// </summary>
public class UpdateUserDto
{
    /// <summary>
    /// Nuevo correo electrónico (opcional).
    /// </summary>
    /// <example>j.doe.new@carwash.com</example>
    [EmailAddress]
    [MaxLength(255)]
    public string? Email { get; set; }

    /// <summary>
    /// Nueva contraseña (opcional, mínimo 6 caracteres).
    /// </summary>
    /// <example>NewPassword123!</example>
    [MinLength(6)]
    public string? Password { get; set; }

    /// <summary>
    /// Nuevo ID de rol (opcional).
    /// </summary>
    /// <example>0</example>
    [Range(0, 1)]
    public int? RoleId { get; set; }

    /// <summary>
    /// Nuevo estado del usuario (opcional).
    /// </summary>
    /// <example>true</example>
    public bool? IsActive { get; set; }
}
