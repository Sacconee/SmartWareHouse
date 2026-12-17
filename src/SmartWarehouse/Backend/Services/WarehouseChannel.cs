using System.Threading.Channels;
using SmartWarehouse.Backend.Models;

namespace SmartWarehouse.Backend.Services;

/// <summary>
/// Buffer limitato thread-safe basato su Channel&lt;Package&gt; per la comunicazione tra produttori e consumatori.
/// </summary>
public sealed class WarehouseChannel
{
    private readonly Channel<Package> _channel;

    public WarehouseChannel(int capacity)
    {
        var options = new BoundedChannelOptions(Math.Max(1, capacity))
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = false,
            SingleWriter = false
        };
        _channel = Channel.CreateBounded<Package>(options);
    }

    public ValueTask WriteAsync(Package package, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(package, cancellationToken);

    public IAsyncEnumerable<Package> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);

    public void Complete() => _channel.Writer.TryComplete();
}
