namespace Blogging.Api.Requests;

/// <summary>
/// Transport-level request contract for POST /post. Named with the "ApiRequest"
/// suffix and mapped down to the application layer's request DTO.
/// </summary>
public sealed record CreatePostApiRequest
{
    public Guid AuthorId { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}
