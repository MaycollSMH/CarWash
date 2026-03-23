namespace CarWash.Api.Common.Dtos.Shared;

/// <summary>
/// Estructura genérica para todas las respuestas de la API.
/// </summary>
/// <typeparam name="T">Tipo de dato del cuerpo de la respuesta.</typeparam>
public class ApiResponseDto<T>
{
    /// <summary>
    /// Indica si la operación fue exitosa.
    /// </summary>
    /// <example>true</example>
    public bool Success { get; set; }

    /// <summary>
    /// Mensaje descriptivo del resultado.
    /// </summary>
    /// <example>Operación completada exitosamente.</example>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Cuerpo de la respuesta con los datos solicitados.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Fecha y hora en que se generó la respuesta (UTC).
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public List<string> Errors { get; set; } = new();

    public static ApiResponseDto<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message ?? string.Empty, Timestamp = DateTime.UtcNow };

    public static ApiResponseDto<T> Fail(string error) =>
        new() { Success = false, Errors = new List<string> { error }, Timestamp = DateTime.UtcNow };

    public static ApiResponseDto<T> Fail(IEnumerable<string> errors) =>
        new() { Success = false, Errors = errors.ToList() };
}
