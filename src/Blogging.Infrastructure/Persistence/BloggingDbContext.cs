using Blogging.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Blogging.Infrastructure.Persistence;

public class BloggingDbContext : DbContext
{
    public BloggingDbContext(DbContextOptions<BloggingDbContext> options) : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BloggingDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
