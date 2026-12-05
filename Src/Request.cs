namespace Sobesiq.Practice;

public record Request(
    Guid Id,
    string Action = "getProfileById" /*, ещё какие-то поля*/
);
