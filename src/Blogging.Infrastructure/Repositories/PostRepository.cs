using Blogging.Domain.Models;
using Blogging.Domain.Repositories;
using Blogging.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Blogging.Infrastructure.Repositories;

public sealed class PostRepository : IPostRepository
{
    private readonly BloggingDbContext _dbContext;

    public PostRepository(BloggingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Post> AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        await _dbContext.Posts.AddAsync(post, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return post;
    }

    public async Task<Post?> GetByIdAsync(Guid id, bool includeAuthor, CancellationToken cancellationToken = default)
    {
        IQueryable<Post> query = _dbContext.Posts.AsNoTracking();

        if (includeAuthor)
        {
            query = query.Include(p => p.Author);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
