using Blogging.Application.Contracts;
using Blogging.Application.Extensions.MappingExtensions;
using Blogging.Application.Requests;
using Blogging.Application.Responses;
using Blogging.Domain.Models;
using Blogging.Domain.Repositories;
using Blogging.SharedKernel.Exceptions;

namespace Blogging.Application.Services;

public sealed class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    private readonly IAuthorRepository _authorRepository;

    public PostService(IPostRepository postRepository, IAuthorRepository authorRepository)
    {
        _postRepository = postRepository;
        _authorRepository = authorRepository;
    }

    public async Task<PostApplicationResponse> CreateAsync(
        CreatePostApplicationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await _authorRepository.ExistsAsync(request.AuthorId, cancellationToken))
        {
            throw NotFoundException.For("Author", request.AuthorId);
        }

        // Domain constructor enforces the invariants.
        var post = new Post(request.AuthorId, request.Title, request.Description, request.Content);

        var created = await _postRepository.AddAsync(post, cancellationToken);

        return created.ToApplicationResponse(includeAuthor: false);
    }

    public async Task<PostApplicationResponse> GetByIdAsync(
        Guid id,
        bool includeAuthor,
        CancellationToken cancellationToken = default)
    {
        var post = await _postRepository.GetByIdAsync(id, includeAuthor, cancellationToken)
                   ?? throw NotFoundException.For("Post", id);

        return post.ToApplicationResponse(includeAuthor);
    }
}
