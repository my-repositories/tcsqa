using Sobesiq.Practice;
using Xunit;

public class RequestProcessorTests : IAsyncLifetime
{
    private readonly NetworkAdapterSimple _adapter = new();
    private readonly RequestProcessor _processor;
    private readonly CancellationTokenSource _cts = new();
    private Task? _runTask;

    public RequestProcessorTests()
    {
        _processor = new RequestProcessor(_adapter);
    }

    public ValueTask InitializeAsync()
    {
        _runTask = Task.Run(() => _processor.RunAsync(_cts.Token));
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();
        if (_runTask != null)
        {
            try
            {
                await _runTask;
            }
            catch (OperationCanceledException)
            {
                // Штатное завершение при отмене токена
            }
        }
        _cts.Dispose();
    }

    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForSingleRequest()
    {
        // Arrange
        var id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var request = new Request(id, "getProfileById");

        // Act
        var response = await _processor.SendAsync(request, _cts.Token);

        // Assert
        Assert.Equal(id, response.Id);
    }

    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForMultipleConcurrentRequests()
    {
        // Arrange
        var ids = new[]
        {
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
        };
        Random.Shared.Shuffle(ids);

        var requests = ids.Select(id => new Request(id, "getProfileById")).ToArray();

        // Act
        var tasks = requests.Select(r => _processor.SendAsync(r, _cts.Token)).ToArray();
        var responses = await Task.WhenAll(tasks);

        // Assert
        var responseIds = responses.Select(r => r.Id).OrderBy(x => x).ToArray();
        var expectedIds = ids.OrderBy(x => x).ToArray();
        Assert.Equal(expectedIds, responseIds);
    }

    [Fact]
    public async Task SendAsync_ResponseIdMatchesRequest_ForEachParallelCall()
    {
        // Arrange
        var ids = new[]
        {
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
        };
        Random.Shared.Shuffle(ids);

        // Act
        var tasks = ids.Select(id =>
                _processor.SendAsync(new Request(id, "getProfileById"), _cts.Token)
            )
            .ToArray();
        var responses = await Task.WhenAll(tasks);

        // Assert — каждый ответ должен соответствовать своему запросу
        foreach (var id in ids)
        {
            Assert.True(responses.Any(r => r.Id == id), $"No response for request {id}");
        }
    }
}
