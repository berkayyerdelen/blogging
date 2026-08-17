using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Blogging.Api.Serialization;

/// <summary>
/// Adapts an <see cref="IPayloadSerializer"/> strategy into MVC's output
/// pipeline. The framework matches the request Accept header against each
/// formatter's <see cref="OutputFormatter.SupportedMediaTypes"/> (honouring
/// q-values and media-type ranges) and, with ReturnHttpNotAcceptable enabled,
/// emits 406 when nothing matches. We stream straight to the response body.
/// </summary>
public sealed class StrategyTextOutputFormatter : TextOutputFormatter
{
    private readonly IPayloadSerializer _serializer;

    public StrategyTextOutputFormatter(IPayloadSerializer serializer)
    {
        _serializer = serializer;

        foreach (var mediaType in serializer.SupportedMediaTypes)
        {
            SupportedMediaTypes.Add(mediaType);
        }

        SupportedEncodings.Add(Encoding.UTF8);
        SupportedEncodings.Add(Encoding.Unicode);
    }

    public override async Task WriteResponseBodyAsync(
        OutputFormatterWriteContext context,
        Encoding selectedEncoding)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(selectedEncoding);

        await _serializer.SerializeAsync(
            context.HttpContext.Response.Body,
            context.Object,
            context.ObjectType ?? context.Object?.GetType() ?? typeof(object),
            selectedEncoding,
            context.HttpContext.RequestAborted);
    }
}
