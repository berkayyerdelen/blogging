using Blogging.Domain.Models;

namespace Blogging.Domain.Repositories;

public interface IPostRepository
{
    Task<Post> AddAsync(Post post, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a post by id. When <paramref name="includeAuthor"/> is true the
    /// related <see cref="Author"/> is eagerly loaded in the same query.
    /// </summary>
    Task<Post?> GetByIdAsync(Guid id, bool includeAuthor, CancellationToken cancellationToken = default);
}
