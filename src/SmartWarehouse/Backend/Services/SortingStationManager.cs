namespace SmartWarehouse.Backend.Services;

/// <summary>
/// Regola l'accesso alle postazioni di smistamento a capacità limitata tramite SemaphoreSlim.
/// </summary>
public sealed class SortingStationManager : IDisposable
{
    private readonly SemaphoreSlim _semaphore;
    private readonly int _timeoutMs;

    public SortingStationManager(int stationCapacity, int timeoutMs)
    {
        int capacity = Math.Max(1, stationCapacity);
        _semaphore = new SemaphoreSlim(capacity, capacity);
        _timeoutMs = Math.Max(100, timeoutMs);
    }

    /// <summary>
    /// Tenta di acquisire una postazione entro il timeout configurato.
    /// </summary>
    public Task<bool> TryAcquireAsync(CancellationToken cancellationToken) =>
        _semaphore.WaitAsync(_timeoutMs, cancellationToken);

    /// <summary>
    /// Rilascia una postazione precedentemente acquisita.
    /// </summary>
    public void Release() => _semaphore.Release();

    public void Dispose() => _semaphore.Dispose();
}
