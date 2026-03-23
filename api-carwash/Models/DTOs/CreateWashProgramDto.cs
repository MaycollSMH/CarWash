using System.ComponentModel.DataAnnotations;

namespace CarWash.Api.Models.DTOs;

public class CreateWashProgramDto
{
    [Required]
    [StringLength(100)]
    public string ProgramId { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [Range(0, 10000)]
    public decimal Price { get; set; }

    [StringLength(10)]
    public string Currency { get; set; } = "HNL";

    public bool IsActive { get; set; } = true;
}
