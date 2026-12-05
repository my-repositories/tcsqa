namespace Sobesiq.Practice;

public class RequestProcessor : IRequestProcessor
{
    private readonly INetworkAdapter _network;

    public RequestProcessor(INetworkAdapter network)
    {
        _network = network ?? throw new ArgumentNullException(nameof(network));
    }

    public Task<Response> SendAsync(Request request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task RunAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
