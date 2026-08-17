using Blogging.Application.Requests;
using Blogging.Application.Responses;

namespace Blogging.Application.Contracts;

public interface IPostService
{
    Task<PostApplicationResponse> CreateAsync(
        CreatePostApplicationRequest request,
        CancellationToken cancellationToken = default);

    Task<PostApplicationResponse> GetByIdAsync(
        Guid id,
        bool includeAuthor,
        CancellationToken cancellationToken = default);
}
