using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Blogging.Api.Serialization;

/// <summary>
/// JSON format strategy. Streams directly to/from the request/response body via
/// System.Text.Json — no intermediate string allocation.
/// </summary>
public sealed class JsonPayloadSerializer : IPayloadSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public IReadOnlyCollection<string> SupportedMediaTypes { get; } =
        new[] { "application/json", "text/json", "application/*+json" };

    public async ValueTask<object?> DeserializeAsync(Stream body, Type type, Encoding encoding, CancellationToken cancellationToken)
    {
        // System.Text.Json works on UTF-8; for other encodings transcode first.
        if (IsUtf8(encoding))
        {
            return await JsonSerializer.DeserializeAsync(body, type, Options, cancellationToken);
        }

        await using var transcoded = Encoding.CreateTranscodingStream(body, encoding, Encoding.UTF8, leaveOpen: true);
        return await JsonSerializer.DeserializeAsync(transcoded, type, Options, cancellationToken);
    }

    public async ValueTask SerializeAsync(Stream body, object? value, Type type, Encoding encoding, CancellationToken cancellationToken)
    {
        if (IsUtf8(encoding))
        {
            await JsonSerializer.SerializeAsync(body, value, type, Options, cancellationToken);
            return;
        }

        await using var transcoded = Encoding.CreateTranscodingStream(body, encoding, Encoding.UTF8, leaveOpen: true);
        await JsonSerializer.SerializeAsync(transcoded, value, type, Options, cancellationToken);
    }

    private static bool IsUtf8(Encoding encoding) => encoding.CodePage == Encoding.UTF8.CodePage;
}
