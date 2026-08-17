using System.Text;
using Blogging.Api.Requests;
using Blogging.Api.Responses;
using Blogging.Api.Serialization;
using FluentAssertions;
using Xunit;

namespace Blogging.Api.Tests;

public class JsonPayloadSerializerTests
{
    private readonly JsonPayloadSerializer _serializer = new();

    [Fact]
    public void SupportedMediaTypes_IncludeJson()
    {
        _serializer.SupportedMediaTypes.Should().Contain("application/json");
    }

    [Fact]
    public async Task Serialize_ThenDeserialize_RoundTrips()
    {
        var original = new CreatePostApiRequest
        {
            AuthorId = Guid.NewGuid(),
            Title = "Hello",
            Description = "Desc",
            Content = "Body",
        };

        using var stream = new MemoryStream();
        await _serializer.SerializeAsync(stream, original, typeof(CreatePostApiRequest), Encoding.UTF8, default);

        stream.Position = 0;
        var result = (CreatePostApiRequest?)await _serializer.DeserializeAsync(
            stream, typeof(CreatePostApiRequest), Encoding.UTF8, default);

        result.Should().NotBeNull();
        result!.Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task Serialize_UsesCamelCase_AndOmitsNulls()
    {
        var response = new PostApiResponse
        {
            Id = Guid.NewGuid(),
            AuthorId = Guid.NewGuid(),
            Title = "T",
            Description = "D",
            Content = "C",
            Author = null, // should be omitted
        };

        using var stream = new MemoryStream();
        await _serializer.SerializeAsync(stream, response, typeof(PostApiResponse), Encoding.UTF8, default);

        var json = Encoding.UTF8.GetString(stream.ToArray());

        json.Should().Contain("\"authorId\":");   // camelCase
        json.Should().NotContain("\"author\":");   // null author omitted
    }

    [Fact]
    public async Task Deserialize_IsCaseInsensitive()
    {
        var json = """{"AUTHORID":"11111111-1111-1111-1111-111111111111","Title":"T","description":"D","CONTENT":"C"}""";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        var result = (CreatePostApiRequest?)await _serializer.DeserializeAsync(
            stream, typeof(CreatePostApiRequest), Encoding.UTF8, default);

        result.Should().NotBeNull();
        result!.Title.Should().Be("T");
        result.AuthorId.Should().Be(Guid.Parse("11111111-1111-1111-1111-111111111111"));
    }
}
