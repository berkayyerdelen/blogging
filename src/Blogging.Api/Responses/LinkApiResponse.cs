namespace Blogging.Api.Responses;

/// <summary>
/// Hypermedia control (HATEOAS) — Richardson Maturity Model level 3.
/// </summary>
public sealed record LinkApiResponse(string Rel, string Href, string Method);
