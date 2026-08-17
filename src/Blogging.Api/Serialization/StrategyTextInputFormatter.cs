using System.Text;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Blogging.Api.Serialization;

/// <summary>
/// Adapts an <see cref="IPayloadSerializer"/> strategy into MVC's input pipeline.
/// The framework selects the right instance from the request Content-Type
/// (returning 415 when none matches) and hands us the negotiated encoding.
/// </summary>
public sealed class StrategyTextInputFormatter : TextInputFormatter
{
    private readonly IPayloadSerializer _serializer;

    public StrategyTextInputFormatter(IPayloadSerializer serializer)
    {
        _serializer = serializer;

        foreach (var mediaType in serializer.SupportedMediaTypes)
        {
            SupportedMediaTypes.Add(mediaType);
        }

        SupportedEncodings.Add(Encoding.UTF8);
        SupportedEncodings.Add(Encoding.Unicode);
    }

    public override async Task<InputFormatterResult> ReadRequestBodyAsync(
        InputFormatterContext context,
        Encoding encoding)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(encoding);

        var request = context.HttpContext.Request;

        try
        {
            var model = await _serializer.DeserializeAsync(
                request.Body, context.ModelType, encoding, context.HttpContext.RequestAborted);

            return model is null
                ? await InputFormatterResult.NoValueAsync()
                : await InputFormatterResult.SuccessAsync(model);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Malformed payload → model-binding failure → [ApiController] emits 400 ProblemDetails.
            context.ModelState.TryAddModelError(context.ModelName, "The request payload could not be read.");
            return await InputFormatterResult.FailureAsync();
        }
    }
}
