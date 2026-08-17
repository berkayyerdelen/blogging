using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Blogging.Domain.Models;
using Blogging.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Blogging.IntegrationTests;

public class HardeningTests : IClassFixture<BloggingApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly BloggingApiFactory _factory;

    public HardeningTests(BloggingApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<Guid> SeedAuthorAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BloggingDbContext>();
        var author = new Author("Grace", "Hopper");
        db.Authors.Add(author);
        await db.SaveChangesAsync();
        return author.Id;
    }

    [Fact]
    public async Task Post_WithOversizedTitle_Returns400_NotServerError()
    {
        var client = _factory.CreateClient();
        var payload = new { authorId = Guid.NewGuid(), title = new string('x', 5000), description = "d", content = "c" };

        var response = await client.PostAsJsonAsync("/post", payload);

        // Caught by validation at the edge — must not reach the DB as a 500.
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_WithUnsupportedAcceptHeader_Returns406()
    {
        var authorId = await SeedAuthorAsync();
        var client = _factory.CreateClient();

        var created = await client.PostAsJsonAsync("/post", new { authorId, title = "T", description = "d", content = "c" });
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("id").GetGuid();

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/post/{id}");
        request.Headers.Accept.Clear();
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

        var response = await client.SendAsync(request);

        // Only JSON is registered; XML is unsupported → 406 (the strategy pipeline works).
        response.StatusCode.Should().Be(HttpStatusCode.NotAcceptable);
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task HealthEndpoints_ReturnHealthy(string path)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(path);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
