namespace CarWash.Api.Common.Dtos.Users;

/// <summary>
/// Información detallada de un usuario.
/// </summary>
public class UserDto
{
    /// <summary>
    /// Identificador único interno.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Nombre de usuario.
    /// </summary>
    /// <example>admin</example>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico.
    /// </summary>
    /// <example>admin@carwash.com</example>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// ID del rol asignado.
    /// </summary>
    /// <example>0</example>
    public int RoleId { get; set; }

    /// <summary>
    /// Nombre del rol.
    /// </summary>
    /// <example>Admin</example>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// Indica si el usuario está habilitado.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }

    /// <summary>
    /// Fecha de creación de la cuenta.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
