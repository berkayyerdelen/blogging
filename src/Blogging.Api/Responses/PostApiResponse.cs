namespace Blogging.Api.Responses;

public sealed record PostApiResponse
{
    public Guid Id { get; init; }

    public Guid AuthorId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;

    /// <summary>Present only when the author was requested via ?includeAuthor=true.</summary>
    public AuthorApiResponse? Author { get; init; }

    /// <summary>Hypermedia links (RMM level 3).</summary>
    public IReadOnlyList<LinkApiResponse> Links { get; init; } = Array.Empty<LinkApiResponse>();
}
