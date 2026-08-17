using Blogging.Domain.Models;
using Blogging.SharedKernel.Exceptions;
using FluentAssertions;
using Xunit;

namespace Blogging.Domain.Tests;

public class AuthorTests
{
    [Fact]
    public void Constructor_TrimsNameAndSurname()
    {
        var author = new Author("  Ada ", " Lovelace ");
        author.Name.Should().Be("Ada");
        author.Surname.Should().Be("Lovelace");
    }

    [Theory]
    [InlineData("", "Lovelace")]
    [InlineData("Ada", "")]
    [InlineData("   ", "Lovelace")]
    public void Constructor_WithBlankFields_Throws(string name, string surname)
    {
        var act = () => new Author(name, surname);
        act.Should().Throw<DomainException>();
    }
}
