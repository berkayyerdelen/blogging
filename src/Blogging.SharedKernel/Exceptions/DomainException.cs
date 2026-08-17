namespace Blogging.SharedKernel.Exceptions;

/// <summary>
/// Raised when a domain invariant is violated. Maps to HTTP 400.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
