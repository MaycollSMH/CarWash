namespace CarWash.Api.Models.DTOs;

/// <summary>
/// Información detallada de un programa de lavado.
/// </summary>
public class WashProgramDto
{
    /// <summary>
    /// ID interno de la base de datos.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Código identificador del programa.
    /// </summary>
    /// <example>PRG-01</example>
    public string ProgramId { get; set; } = string.Empty;

    /// <summary>
    /// Nombre comercial del programa.
    /// </summary>
    /// <example>Lavado Full</example>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada del servicio.
    /// </summary>
    /// <example>Lavado exterior, aspirado y encerado.</example>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Precio del servicio.
    /// </summary>
    /// <example>250.00</example>
    public decimal Price { get; set; }

    /// <summary>
    /// Moneda del precio (HNL, USD).
    /// </summary>
    /// <example>HNL</example>
    public string Currency { get; set; } = "HNL";

    /// <summary>
    /// Indica si el programa está disponible para su selección.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }

    /// <summary>
    /// Fecha de registro inicial.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Fecha de última modificación.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
