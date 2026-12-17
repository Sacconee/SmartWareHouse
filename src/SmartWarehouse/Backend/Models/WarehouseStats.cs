namespace SmartWarehouse.Backend.Models;

/// <summary>
/// Raccoglie in modo thread-safe le statistiche della simulazione.
/// </summary>
public sealed class WarehouseStats
{
    private long _generatedCount;
    private long _sortedCount;
    private long _stationTimeoutCount;
    private long _totalWaitTimeMs;
    private readonly object _waitLock = new();

    public long GeneratedCount => Interlocked.Read(ref _generatedCount);
    public long SortedCount => Interlocked.Read(ref _sortedCount);
    public long StationTimeoutCount => Interlocked.Read(ref _stationTimeoutCount);

    public double AverageWaitTimeMs
    {
        get
        {
            lock (_waitLock)
            {
                long sorted = Interlocked.Read(ref _sortedCount);
                return sorted == 0 ? 0.0 : (double)_totalWaitTimeMs / sorted;
            }
        }
    }

    public void IncrementGenerated() => Interlocked.Increment(ref _generatedCount);

    public void RecordSorted(double waitTimeMs)
    {
        Interlocked.Increment(ref _sortedCount);
        lock (_waitLock)
        {
            _totalWaitTimeMs += (long)Math.Max(0, waitTimeMs);
        }
    }

    public void IncrementStationTimeout() => Interlocked.Increment(ref _stationTimeoutCount);
}
