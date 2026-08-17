namespace Blogging.Application.Requests;

/// <summary>
/// Application-level input DTO for creating a post. Transport/serialisation
/// concerns are handled in the API layer and mapped down to this type.
/// </summary>
public sealed record CreatePostApplicationRequest(
    Guid AuthorId,
    string Title,
    string Description,
    string Content);
