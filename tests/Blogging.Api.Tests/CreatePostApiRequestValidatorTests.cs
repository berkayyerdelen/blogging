using Blogging.Api.Requests;
using Blogging.Api.Validation;
using FluentValidation.TestHelper;
using Xunit;

namespace Blogging.Api.Tests;

public class CreatePostApiRequestValidatorTests
{
    private readonly CreatePostApiRequestValidator _validator = new();

    private static CreatePostApiRequest Valid() => new()
    {
        AuthorId = Guid.NewGuid(),
        Title = "A title",
        Description = "A description",
        Content = "Some content",
    };

    [Fact]
    public void ValidRequest_HasNoErrors()
    {
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyAuthorId_Fails()
    {
        var request = Valid() with { AuthorId = Guid.Empty };
        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.AuthorId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankTitle_Fails(string title)
    {
        var request = Valid() with { Title = title };
        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void TitleOver300Chars_Fails()
    {
        var request = Valid() with { Title = new string('x', 301) };
        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void DescriptionOver1000Chars_Fails()
    {
        var request = Valid() with { Description = new string('x', 1001) };
        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void NullContent_Fails()
    {
        var request = Valid() with { Content = null! };
        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Content);
    }

    [Fact]
    public void EmptyContent_IsAllowed()
    {
        var request = Valid() with { Content = string.Empty };
        _validator.TestValidate(request).ShouldNotHaveValidationErrorFor(x => x.Content);
    }
}
