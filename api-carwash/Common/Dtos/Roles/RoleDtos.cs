using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Common.Dtos.Roles;

/// <summary>
/// Representa un rol de usuario en el sistema.
/// </summary>
public class RoleDto
{
    /// <summary>ID del rol.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Nombre del rol.</summary>
    /// <example>Admin</example>
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// DTO para la creación de un nuevo rol.
/// </summary>
public class RoleCreateDto
{
    /// <summary>ID del rol a crear (debe ser proporcionado manualmente).</summary>
    /// <example>2</example>
    [Required]
    public int Id { get; set; }

    /// <summary>Nombre del rol.</summary>
    /// <example>Operador</example>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// DTO para la actualización de un rol existente.
/// </summary>
public class RoleUpdateDto
{
    /// <summary>Nuevo nombre del rol.</summary>
    /// <example>Supervisor</example>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}
