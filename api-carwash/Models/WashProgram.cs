using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("ProgramasLavado")]
public class WashProgram
{
    [Column("Id")]
    public int Id { get; set; }

    /// <summary>AWOARA program identifier</summary>
    [Column("IdPrograma")]
    public string ProgramId { get; set; } = string.Empty;

    [Column("Nombre")]
    public string Name { get; set; } = string.Empty;

    [Column("Descripcion")]
    public string? Description { get; set; }

    [Column("Precio")]
    public decimal Price { get; set; }

    [Column("Moneda")]
    public string Currency { get; set; } = "HNL";

    [Column("Activo")]
    public bool IsActive { get; set; } = true;

    [Column("CreadoEn")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("ActualizadoEn")]
    public DateTime? UpdatedAt { get; set; }
}
