namespace Sobesiq.Practice;

/// <summary>
/// С удалённым сервером установлено единственное (мультиплексированное) соединение.
/// ❗ Ответы могут приходить в произвольном порядке и с произвольными задержками.
/// ❗ INetworkAdapter не является потокобезопасным.
/// </summary>
public interface INetworkAdapter
{
    Task WriteAsync(Request request, CancellationToken cancellationToken);
    Task<Response> ReadAsync(CancellationToken cancellationToken);
}
