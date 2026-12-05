using System.Collections.Concurrent;

namespace Sobesiq.Practice;

public sealed class NetworkAdapterSimple : INetworkAdapter
{
    private readonly ConcurrentDictionary<Guid, Response> _pending = new();
    private readonly Random _random = new();

    public Task WriteAsync(Request request, CancellationToken cancellationToken)
    {
        _pending[request.Id] = new Response(request.Id);
        Console.WriteLine($"[simple] wrote: {request.Id}");
        return Task.CompletedTask;
    }

    public async Task<Response> ReadAsync(CancellationToken cancellationToken)
    {
        var delay = _random.Next(50, 500);
        await Task.Delay(delay, cancellationToken);

        var pair = _pending.OrderBy(x => x.Key).FirstOrDefault();
        if (pair.Key == default)
            throw new InvalidOperationException("No pending responses");

        _pending.TryRemove(pair.Key, out _);
        Console.WriteLine($"[simple] read: {pair.Value.Id} (delayed {delay}ms)");
        return Task.FromResult(pair.Value);
    }
}
