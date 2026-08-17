namespace Blogging.SharedKernel.Exceptions;

/// <summary>
/// Raised when a requested resource does not exist. Maps to HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public static NotFoundException For(string resource, object id) =>
        new($"{resource} with id '{id}' was not found.");
}
