namespace Blogging.Api.Responses;

public sealed record AuthorApiResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Surname { get; init; } = string.Empty;
}
