namespace SmartWarehouse.Backend.Models;

/// <summary>
/// Parametri configurabili per una singola esecuzione della simulazione.
/// </summary>
public sealed class SimulationConfig
{
    public int ProducerCount { get; set; } = 3;
    public int OperatorCount { get; set; } = 4;
    public int BufferCapacity { get; set; } = 10;
    public int StationCapacity { get; set; } = 2;
    public int SimulationDurationSeconds { get; set; } = 15;
    public int MinProduceDelayMs { get; set; } = 150;
    public int MaxProduceDelayMs { get; set; } = 400;
    public int MinSortDelayMs { get; set; } = 250;
    public int MaxSortDelayMs { get; set; } = 600;
    public int StationAcquireTimeoutMs { get; set; } = 2000;
}
