namespace CarWash.Api.Common.Dtos.Auth;

/// <summary>
/// Respuesta exitosa del inicio de sesión con token JWT.
/// </summary>
public class LoginResponseDto
{
    /// <summary>
    /// Token de acceso JWT (Bearer).
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del usuario autenticado.
    /// </summary>
    /// <example>admin</example>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Rol asignado al usuario.
    /// </summary>
    /// <example>Admin</example>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora de expiración del token.
    /// </summary>
    public DateTime Expiration { get; set; }
}
