using Blogging.Domain.Repositories;
using Blogging.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Blogging.Infrastructure.Repositories;

public sealed class AuthorRepository : IAuthorRepository
{
    private readonly BloggingDbContext _dbContext;

    public AuthorRepository(BloggingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbContext.Authors.AnyAsync(a => a.Id == id, cancellationToken);
}
