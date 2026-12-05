using System.Collections.Concurrent;

namespace Sobesiq.Practice;

public class RequestProcessor : IRequestProcessor
{
    private readonly INetworkAdapter _network;
    private ConcurrentDictionary<Guid, Request> _requests = new();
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

            var request = _requests.First(kv => kv.Value.Id == response.Id);
            _requests.TryRemove(request);
        }
    }

    public async Task<Response> SendAsync(Request request, CancellationToken cancellationToken)
    {
        _requests[request.Id] = request;
        await _network.WriteAsync(request, cancellationToken);

        // TODO: FIXME: use while + await Task.Delay instead
        for (Response? response = null; response == null; Thread.Sleep(100))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_responses.TryRemove(request.Id, out response))
            {
                return response;
            }
        }

        throw new InvalidDataException();
    }
}
