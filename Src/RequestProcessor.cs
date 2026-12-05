using System.Collections.Concurrent;

namespace Sobesiq.Practice;

public class RequestProcessor : IRequestProcessor
{
    private readonly INetworkAdapter _network;
    private ConcurrentDictionary<Guid, TaskCompletionSource<Response>> _requests = new();
    private ConcurrentDictionary<Guid, Response> _responses = new();

    public RequestProcessor(INetworkAdapter network)
    {
        _network = network ?? throw new ArgumentNullException(nameof(network));
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        // TODO: FIXME: use while + await Task.Delay instead
        for (; true; Thread.Sleep(100))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!_requests.Any())
            {
                continue;
            }

            var response = await _network.ReadAsync(cancellationToken);
            _responses[response.Id] = response;

            if (_requests.TryRemove(response.Id, out var tcs))
            {
                tcs.TrySetResult(response);
            }
        }
    }

    public async Task<Response> SendAsync(Request request, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<Response>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _requests[request.Id] = tcs;

        try
        {
            await _network.WriteAsync(request, cancellationToken);
            return await tcs.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            _requests.TryRemove(request.Id, out _);
        }
    }
}
