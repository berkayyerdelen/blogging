using Blogging.Application.Responses;
using Blogging.Domain.Models;

namespace Blogging.Application.Extensions.MappingExtensions;

internal static class PostMappingExtensions
{
    public static PostApplicationResponse ToApplicationResponse(this Post post, bool includeAuthor)
    {
        return new PostApplicationResponse(
            post.Id,
            post.AuthorId,
            post.Title,
            post.Description,
            post.Content,
            includeAuthor && post.Author is not null
                ? post.Author.ToApplicationResponse()
                : null);
    }

    public static AuthorApplicationResponse ToApplicationResponse(this Author author) =>
        new(author.Id, author.Name, author.Surname);
}
