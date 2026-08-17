using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Blogging.Infrastructure.Persistence;

/// <summary>
/// Used by `dotnet ef migrations add` at design time so the tooling can build
/// the context without spinning up the full web host.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<BloggingDbContext>
{
    public BloggingDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("BLOGGING_DB_CONNECTION")
                               ?? "Host=localhost;Port=5432;Database=blogging;Username=blogging;Password=blogging";

        var options = new DbContextOptionsBuilder<BloggingDbContext>()
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(BloggingDbContext).Assembly.FullName))
            .Options;

        return new BloggingDbContext(options);
    }
}
