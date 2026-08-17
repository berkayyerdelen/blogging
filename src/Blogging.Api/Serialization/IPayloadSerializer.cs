using System.Text;

namespace Blogging.Api.Serialization;

/// <summary>
/// A format strategy (JSON now, XML later). Each strategy declares the media
/// types it owns and streams payloads to/from the HTTP body. Strategies are
/// selected per-request by MVC's content-negotiation pipeline via the
/// <see cref="StrategyTextInputFormatter"/> / <see cref="StrategyTextOutputFormatter"/>
/// adapters — no controller ever picks a strategy by hand.
/// </summary>
public interface IPayloadSerializer
{
    IReadOnlyCollection<string> SupportedMediaTypes { get; }

    ValueTask<object?> DeserializeAsync(Stream body, Type type, Encoding encoding, CancellationToken cancellationToken);

    ValueTask SerializeAsync(Stream body, object? value, Type type, Encoding encoding, CancellationToken cancellationToken);
}
