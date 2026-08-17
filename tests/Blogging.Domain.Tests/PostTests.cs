using Blogging.Domain.Models;
using Blogging.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace Blogging.Domain.Tests;

public class PostTests
{
    private static readonly Guid AuthorId = Guid.NewGuid();

    [Fact]
    public void Constructor_WithValidData_CreatesPost()
    {
        var post = new Post(AuthorId, "  Title  ", "  desc  ", "  body  ");

        post.Id.Should().NotBe(Guid.Empty);
        post.AuthorId.Should().Be(AuthorId);
        post.Title.Should().Be("Title");
        post.Description.Should().Be("desc");
        post.Content.Should().Be("body");
    }

    [Fact]
    public void Constructor_WithEmptyAuthor_Throws()
    {
        var act = () => new Post(Guid.Empty, "Title", "d", "c");
        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankTitle_Throws(string title)
    {
        var act = () => new Post(AuthorId, title, "d", "c");
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Constructor_WithNullDescriptionAndContent_DefaultsToEmpty()
    {
        var post = new Post(AuthorId, "Title", null!, null!);
        post.Description.Should().BeEmpty();
        post.Content.Should().BeEmpty();
    }
}
