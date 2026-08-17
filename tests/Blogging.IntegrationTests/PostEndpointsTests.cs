using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Blogging.Domain.Models;
using Blogging.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Blogging.IntegrationTests;

public class PostEndpointsTests : IClassFixture<BloggingApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly BloggingApiFactory _factory;

    public PostEndpointsTests(BloggingApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<Guid> SeedAuthorAsync(string name = "Ada", string surname = "Lovelace")
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BloggingDbContext>();
        var author = new Author(name, surname);
        db.Authors.Add(author);
        await db.SaveChangesAsync();
        return author.Id;
    }

    [Fact]
    public async Task Post_CreatesPost_Returns201WithLocation()
    {
        var authorId = await SeedAuthorAsync();
        var client = _factory.CreateClient();

        var payload = new { authorId, title = "Hello", description = "A greeting", content = "World" };
        var response = await client.PostAsJsonAsync("/post", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        body.GetProperty("id").GetGuid().Should().NotBe(Guid.Empty);
        body.GetProperty("title").GetString().Should().Be("Hello");
        body.GetProperty("links").GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Post_WithUnknownAuthor_Returns404()
    {
        var client = _factory.CreateClient();
        var payload = new { authorId = Guid.NewGuid(), title = "x", description = "d", content = "c" };

        var response = await client.PostAsJsonAsync("/post", payload);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_WithBlankTitle_Returns400()
    {
        var authorId = await SeedAuthorAsync();
        var client = _factory.CreateClient();
        var payload = new { authorId, title = "", description = "d", content = "c" };

        var response = await client.PostAsJsonAsync("/post", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_ExistingPost_Returns200()
    {
        var authorId = await SeedAuthorAsync();
        var client = _factory.CreateClient();
        var created = await client.PostAsJsonAsync("/post", new { authorId, title = "T", description = "d", content = "c" });
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("id").GetGuid();

        var response = await client.GetAsync($"/post/{id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        body.GetProperty("id").GetGuid().Should().Be(id);
        // author is null when not requested, and null values are omitted from the payload
        var hasAuthor = body.TryGetProperty("author", out var author)
                        && author.ValueKind is not JsonValueKind.Null;
        hasAuthor.Should().BeFalse();
    }

    [Fact]
    public async Task Get_WithIncludeAuthor_EmbedsAuthor()
    {
        var authorId = await SeedAuthorAsync("Alan", "Turing");
        var client = _factory.CreateClient();
        var created = await client.PostAsJsonAsync("/post", new { authorId, title = "T", description = "d", content = "c" });
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("id").GetGuid();

        var response = await client.GetAsync($"/post/{id}?includeAuthor=true");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Json);
        var author = body.GetProperty("author");
        author.GetProperty("name").GetString().Should().Be("Alan");
        author.GetProperty("surname").GetString().Should().Be("Turing");
    }

    [Fact]
    public async Task Get_MissingPost_Returns404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/post/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_RespectsJsonAcceptHeader_AndContentType()
    {
        var authorId = await SeedAuthorAsync();
        var client = _factory.CreateClient();

        var json = JsonSerializer.Serialize(new { authorId, title = "T", description = "d", content = "c" });
        using var request = new HttpRequestMessage(HttpMethod.Post, "/post")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
        request.Headers.Accept.ParseAdd("application/json");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/json");
    }
}
