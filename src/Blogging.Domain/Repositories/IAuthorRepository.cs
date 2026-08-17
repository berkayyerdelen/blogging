namespace Blogging.Domain.Repositories;

public interface IAuthorRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
