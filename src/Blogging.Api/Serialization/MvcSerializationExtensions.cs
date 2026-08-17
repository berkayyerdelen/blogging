using Microsoft.AspNetCore.Mvc;

namespace Blogging.Api.Serialization;

public static class MvcSerializationExtensions
{
    /// <summary>
    /// Replaces MVC's default formatters with our strategy-backed ones. To add
    /// XML later: implement <see cref="IPayloadSerializer"/> for XML and add it
    /// to <see cref="Serializers"/> — nothing else changes.
    /// </summary>
    private static readonly IPayloadSerializer[] Serializers =
    {
        new JsonPayloadSerializer(),
        // new XmlPayloadSerializer(),
    };

    public static void AddPayloadFormatters(this MvcOptions options)
    {
        options.InputFormatters.Clear();
        options.OutputFormatters.Clear();

        foreach (var serializer in Serializers)
        {
            options.InputFormatters.Add(new StrategyTextInputFormatter(serializer));
            options.OutputFormatters.Add(new StrategyTextOutputFormatter(serializer));
        }

        // Respect the Accept header strictly: 406 instead of silently falling back.
        options.ReturnHttpNotAcceptable = true;
    }
}
