using Sobesiq.Practice;

var adapter = new NetworkAdapterSimple();
var processor = new RequestProcessor(adapter);

await processor.RunAsync(CancellationToken.None);

var ids = new[]
{
    Guid.Parse("11111111-1111-1111-1111-111111111111"),
    Guid.Parse("22222222-2222-2222-2222-222222222222"),
    Guid.Parse("33333333-3333-3333-3333-333333333333"),
};

var tasks = ids
    .Select(id => processor.SendAsync(new Request(id, "getProfileById"), CancellationToken.None))
    .ToArray();
var responses = await Task.WhenAll(tasks);

bool ok = true;
for (int i = 0; i < ids.Length; i++)
{
    var match = responses[i].Id == ids[i];
    Console.WriteLine($"[{i}] expected={ids[i]:N}  got={responses[i].Id:N}  {(match ? "OK" : "FAIL")}");
    if (!match) ok = false;
}

Console.WriteLine(ok ? "All passed." : "Some failed.");
