using Blogging.Api.Requests;
using Blogging.Api.Responses;
using Blogging.Application.Requests;
using Blogging.Application.Responses;

namespace Blogging.Api.Mapping;

internal static class PostApiMappingExtensions
{
    public static CreatePostApplicationRequest ToApplicationRequest(this CreatePostApiRequest request) =>
        new(request.AuthorId, request.Title, request.Description, request.Content);

    public static PostApiResponse ToApiResponse(
        this PostApplicationResponse response,
        IReadOnlyList<LinkApiResponse> links) =>
        new()
        {
            Id = response.Id,
            AuthorId = response.AuthorId,
            Title = response.Title,
            Description = response.Description,
            Content = response.Content,
            Author = response.Author is null
                ? null
                : new AuthorApiResponse
                {
                    Id = response.Author.Id,
                    Name = response.Author.Name,
                    Surname = response.Author.Surname,
                },
            Links = links,
        };
}
