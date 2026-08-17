namespace Blogging.Application.Responses;

/// <summary>
/// Application-level output DTO for a post. <see cref="Author"/> is populated
/// only when the caller requested the author be included.
/// </summary>
public sealed record PostApplicationResponse(
    Guid Id,
    Guid AuthorId,
    string Title,
    string Description,
    string Content,
    AuthorApplicationResponse? Author);
