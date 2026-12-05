using Sobesiq.Practice;
using Xunit;

public class RequestProcessorTests
{
    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForSingleRequest()
    {
        // Arrange
        var adapter = new NetworkAdapterSimple();
        var processor = new RequestProcessor(adapter);

        var id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var request = new Request(id, "getProfileById");

        // Act
        var response = await processor.SendAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal(id, response.Id);
    }

    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForMultipleConcurrentRequests()
    {
        // Arrange
        var adapter = new NetworkAdapterSimple();
        var processor = new RequestProcessor(adapter);

        var ids = new[]
        {
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
        };

        var requests = ids.Select(id => new Request(id, "getProfileById")).ToArray();

        // Act
        var tasks = requests.Select(r => processor.SendAsync(r, CancellationToken.None)).ToArray();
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
        var adapter = new NetworkAdapterSimple();
        var processor = new RequestProcessor(adapter);

        var ids = new[]
        {
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
        };

        // Act
        var tasks = ids.Select(id =>
                processor.SendAsync(new Request(id, "getProfileById"), CancellationToken.None)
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
