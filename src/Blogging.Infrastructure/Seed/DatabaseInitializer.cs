using Blogging.Domain.Models;
using Blogging.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Blogging.Infrastructure.Seed;

/// <summary>
/// Schema and seed operations. Authors are seeded (there is no author endpoint),
/// with fixed ids so posts can reference a known author.
/// </summary>
public static class DatabaseInitializer
{
    public static readonly Guid AdaLovelaceId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid AlanTuringId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static Task MigrateAsync(BloggingDbContext dbContext, CancellationToken cancellationToken = default) =>
        dbContext.Database.MigrateAsync(cancellationToken);

    public static async Task SeedAsync(BloggingDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Authors.AnyAsync(cancellationToken))
        {
            return;
        }

        dbContext.Authors.AddRange(
            CreateAuthor(AdaLovelaceId, "Ada", "Lovelace"),
            CreateAuthor(AlanTuringId, "Alan", "Turing"));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Author CreateAuthor(Guid id, string name, string surname)
    {
        var author = new Author(name, surname);
        // Override the domain-generated id with a fixed one for referenceable seed data.
        typeof(Author).GetProperty(nameof(Author.Id))!.SetValue(author, id);
        return author;
    }
}
