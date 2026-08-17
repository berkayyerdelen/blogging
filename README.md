# Blogging API

A small .NET 10 API for blog posts, backed by PostgreSQL. Payloads are JSON, but
the serialization is built on a pluggable strategy so XML (or both) can be added
later without changing the controllers.

## Endpoints

- `POST /post` — create a post
- `GET /post/{id}` — get a post; add `?includeAuthor=true` to embed the author

Authors are seeded (no author endpoint). Two fixed author ids are available:

- Ada Lovelace: `11111111-1111-1111-1111-111111111111`
- Alan Turing: `22222222-2222-2222-2222-222222222222`

## Run

Requires Docker.

```bash
docker compose up -d --build
```

Starts PostgreSQL, applies migrations, seeds the authors, and starts the API.

- API base URL: `http://localhost:8081`
- Swagger UI: `http://localhost:8081/swagger`

Stop with `docker compose down` (add `-v` to also reset the database).

## Example requests

Create a post (using a seeded author id):

```bash
curl -X POST http://localhost:8081/post \
  -H "Content-Type: application/json" \
  -d '{"authorId":"11111111-1111-1111-1111-111111111111","title":"Hello","description":"My first post","content":"Hello world"}'
```

Get a post by id (use the `id` returned above):

```bash
curl http://localhost:8081/post/PASTE-POST-ID
```

Get a post including its author:

```bash
curl "http://localhost:8081/post/PASTE-POST-ID?includeAuthor=true"
```

## Design & why it's built this way

**Layered (clean) architecture.** The solution is split into projects whose
dependencies only point inward, which keeps the business rules independent of the
framework and easy to test:

- `Blogging.Domain` — entities (`Author`, `Post`) and repository interfaces. No
  framework references; the model enforces its own invariants.
- `Blogging.Application` — use cases (`PostService`) and application-level
  request/response DTOs. Orchestrates the domain; knows nothing about HTTP.
- `Blogging.Infrastructure` — EF Core, PostgreSQL, migrations, repository
  implementations. The only place that talks to the outside world.
- `Blogging.Api` — controllers, HTTP DTOs, serialization, composition root.

Each layer maps to the next rather than sharing types: `*ApiRequest/Response`
(transport) ↔ `*ApplicationRequest/Response` (use case) ↔ domain entities. That
decoupling means a change to the JSON contract never leaks into the domain, and
vice versa.

**Swappable serialization (the main point of the brief).** The task says JSON
now, but XML or both later — so the format must not be hard-wired. Serialization
is a strategy (`IPayloadSerializer`) with one implementation today
(`JsonPayloadSerializer`). Rather than re-implementing content negotiation by
hand, each strategy is adapted into ASP.NET Core's own formatter pipeline
(`StrategyTextInputFormatter` / `StrategyTextOutputFormatter`). The framework then
picks the format per request from the `Content-Type` and `Accept` headers
(returning `415`/`406` correctly). Adding XML is one new class registered in one
place — no controller changes. That's why an unsupported `Accept` (e.g.
`application/xml`) returns `406` today.

**REST maturity (Richardson).** Resources are addressed as `/post/{id}`; the
correct HTTP verbs and status codes are used (`201 Created` + `Location` on
create, `200/400/404/406`); and responses carry hypermedia `links` (HATEOAS) so a
client can discover related actions (`self`, `with-author`) instead of hard-coding
URLs.

**GUID keys.** Ids are client-generated `Guid`s created in the domain, so an
entity has its identity before it ever touches the database — no insert round-trip
to learn the id, and ids can be generated anywhere (useful for distributed or
offline scenarios).

**PostgreSQL + gated migrations.** Data lives in PostgreSQL via EF Core. Schema
changes are applied by an explicit one-shot `migrator` step before the API starts,
rather than on app boot, so releasing code and changing the schema stay separate
concerns.

## Tests

```bash
dotnet test
```

`Blogging.Domain.Tests` and `Blogging.Application.Tests` are fast unit tests;
`Blogging.IntegrationTests` runs full HTTP round-trips against a real PostgreSQL
started via Testcontainers (Docker must be running).
