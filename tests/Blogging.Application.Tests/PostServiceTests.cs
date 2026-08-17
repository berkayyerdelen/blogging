using Blogging.Application.Requests;
using Blogging.Application.Services;
using Blogging.Domain.Models;
using Blogging.Domain.Repositories;
using Blogging.SharedKernel.Exceptions;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Blogging.Application.Tests;

public class PostServiceTests
{
    private readonly IPostRepository _postRepository = Substitute.For<IPostRepository>();
    private readonly IAuthorRepository _authorRepository = Substitute.For<IAuthorRepository>();

    private PostService CreateSut() => new(_postRepository, _authorRepository);

    [Fact]
    public async Task CreateAsync_WhenAuthorMissing_ThrowsNotFound()
    {
        var authorId = Guid.NewGuid();
        _authorRepository.ExistsAsync(authorId, Arg.Any<CancellationToken>()).Returns(false);

        var act = () => CreateSut().CreateAsync(new CreatePostApplicationRequest(authorId, "T", "D", "C"));

        await act.Should().ThrowAsync<NotFoundException>();
        await _postRepository.DidNotReceive().AddAsync(Arg.Any<Post>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WhenAuthorExists_PersistsAndReturnsResponse()
    {
        var authorId = Guid.NewGuid();
        _authorRepository.ExistsAsync(authorId, Arg.Any<CancellationToken>()).Returns(true);
        _postRepository.AddAsync(Arg.Any<Post>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<Post>());

        var result = await CreateSut().CreateAsync(new CreatePostApplicationRequest(authorId, "Title", "Desc", "Body"));

        result.Id.Should().NotBe(Guid.Empty);
        result.AuthorId.Should().Be(authorId);
        result.Title.Should().Be("Title");
        result.Author.Should().BeNull(); // create never embeds the author
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        _postRepository.GetByIdAsync(id, false, Arg.Any<CancellationToken>()).Returns((Post?)null);

        var act = () => CreateSut().GetByIdAsync(id, includeAuthor: false);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_WithIncludeAuthor_EmbedsAuthor()
    {
        var author = new Author("Ada", "Lovelace");
        var post = new Post(author.Id, "Title", "Desc", "Body");
        SetAuthor(post, author);

        _postRepository.GetByIdAsync(post.Id, true, Arg.Any<CancellationToken>()).Returns(post);

        var result = await CreateSut().GetByIdAsync(post.Id, includeAuthor: true);

        result.Author.Should().NotBeNull();
        result.Author!.Name.Should().Be("Ada");
        result.Author.Surname.Should().Be("Lovelace");
    }

    [Fact]
    public async Task GetByIdAsync_WithoutIncludeAuthor_DoesNotEmbedAuthor()
    {
        var post = new Post(Guid.NewGuid(), "Title", "Desc", "Body");

        _postRepository.GetByIdAsync(post.Id, false, Arg.Any<CancellationToken>()).Returns(post);

        var result = await CreateSut().GetByIdAsync(post.Id, includeAuthor: false);

        result.Author.Should().BeNull();
    }

    private static void SetAuthor(Post post, Author author) =>
        typeof(Post).GetProperty("Author")!.SetValue(post, author);
}
