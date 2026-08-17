using Asp.Versioning;
using Blogging.Api.Mapping;
using Blogging.Api.Requests;
using Blogging.Api.Responses;
using Blogging.Application.Contracts;
using Blogging.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Blogging.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("post")]
[Produces("application/json")]
public sealed class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpPost(Name = "CreatePost")]
    [ProducesResponseType(typeof(PostApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostApiResponse>> Create(
        [FromBody] CreatePostApiRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _postService.CreateAsync(request.ToApplicationRequest(), cancellationToken);
        var body = created.ToApiResponse(BuildLinks(created));

        return CreatedAtRoute("GetPostById", new { id = created.Id }, body);
    }

    [HttpGet("{id:guid}", Name = "GetPostById")]
    [ProducesResponseType(typeof(PostApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostApiResponse>> GetById(
        Guid id,
        [FromQuery] bool includeAuthor = false,
        CancellationToken cancellationToken = default)
    {
        var post = await _postService.GetByIdAsync(id, includeAuthor, cancellationToken);
        return Ok(post.ToApiResponse(BuildLinks(post)));
    }

    private IReadOnlyList<LinkApiResponse> BuildLinks(PostApplicationResponse post)
    {
        var links = new List<LinkApiResponse>
        {
            new("self", Link("GetPostById", new { id = post.Id }), "GET"),
            new("create", Link("CreatePost", null), "POST"),
            new("with-author", Link("GetPostById", new { id = post.Id, includeAuthor = true }), "GET"),
            new("author", Link("GetAuthorById", new { id = post.AuthorId }), "GET"),
        };

        return links;
    }

    private string Link(string routeName, object? values) =>
        Url.Link(routeName, values) ?? Url.RouteUrl(routeName, values) ?? string.Empty;
}
