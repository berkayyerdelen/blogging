using Blogging.Api.Requests;
using FluentValidation;

namespace Blogging.Api.Validation;

public sealed class CreatePostApiRequestValidator : AbstractValidator<CreatePostApiRequest>
{
    public CreatePostApiRequestValidator()
    {
        RuleFor(x => x.AuthorId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Content).NotNull();
    }
}
