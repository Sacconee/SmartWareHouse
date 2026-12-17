namespace SmartWarehouse.Backend.Models;

/// <summary>
/// Livello di priorità di un pacco in ingresso.
/// </summary>
public enum PackagePriority
{
    Standard = 0,
    Express = 1
}

/// <summary>
/// Rappresenta un singolo pacco gestito dal centro logistico.
/// </summary>
public sealed record Package(
    int Id,
    int EntranceId,
    PackagePriority Priority,
    DateTimeOffset CreatedAtUtc
);
