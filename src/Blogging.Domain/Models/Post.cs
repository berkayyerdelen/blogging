using Blogging.SharedKernel.Exceptions;

namespace Blogging.Domain.Models;

/// <summary>
/// A blog post belonging to a single <see cref="Author"/>.
/// </summary>
public class Post
{
    // EF Core materialisation constructor.
    private Post()
    {
    }

    public Post(Guid authorId, string title, string description, string content)
    {
        if (authorId == Guid.Empty)
        {
            throw new DomainException("A post must reference a valid author.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Post title is required.");
        }

        Id = Guid.NewGuid();
        AuthorId = authorId;
        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
        Content = content?.Trim() ?? string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid AuthorId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public Author? Author { get; private set; }
}
