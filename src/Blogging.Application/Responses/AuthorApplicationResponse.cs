namespace Blogging.Application.Responses;

public sealed record AuthorApplicationResponse(
    Guid Id,
    string Name,
    string Surname);
