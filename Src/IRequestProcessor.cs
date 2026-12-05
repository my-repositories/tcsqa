namespace Sobesiq.Practice;

public interface IRequestProcessor
{
    /// <summary>
    /// ❗ При отмене CancellationToken не обязательно гарантировать,
    /// ❗ что запрос не будет отправлен на сервер.
    /// </summary>
    Task<Response> SendAsync(Request request, CancellationToken cancellationToken);

    /// <summary>Вспомогательный метод. Гарантированно вызывается 1 раз при старте.</summary>
    Task RunAsync(CancellationToken cancellationToken);
}
