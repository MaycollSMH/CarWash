namespace CarWash.Api.Common.Dtos.Shared;

/// <summary>
/// Representa un conjunto de datos paginado.
/// </summary>
/// <typeparam name="T">Tipo de los elementos en la lista.</typeparam>
public class PagedResultDto<T>
{
    /// <summary>
    /// Lista de elementos de la página actual.
    /// </summary>
    public IEnumerable<T> Items { get; set; } = [];

    /// <summary>
    /// Número total de registros en la base de datos (sin paginar).
    /// </summary>
    /// <example>150</example>
    public int TotalCount { get; set; }

    /// <summary>
    /// Número de la página actual.
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; }

    /// <summary>
    /// Cantidad de elementos por página.
    /// </summary>
    /// <example>20</example>
    public int PageSize { get; set; }

    /// <summary>
    /// Total de páginas calculadas.
    /// </summary>
    /// <example>8</example>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
