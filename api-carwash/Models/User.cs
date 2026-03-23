using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("Usuarios")]
public class User
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("NombreUsuario")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("PasswordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("IdRol")]
    public int RoleId { get; set; } = 1;

    [ForeignKey(nameof(RoleId))]
    public Role Role { get; set; } = null!;

    [Column("Activo")]
    public bool IsActive { get; set; } = true;

    [Column("CreadoEn")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
