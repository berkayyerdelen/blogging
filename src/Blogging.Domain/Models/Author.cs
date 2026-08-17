namespace Blogging.Domain.Models;

/// <summary>
/// An author writes zero or more <see cref="Post"/>s.
/// </summary>
public class Author
{
    private readonly List<Post> _posts = new();

    // EF Core materialisation constructor.
    private Author()
    {
    }

    public Author(string name, string surname)
    {
        Id = Guid.NewGuid();
        Rename(name, surname);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Surname { get; private set; } = string.Empty;

    public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

    public void Rename(string name, string surname)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Blogging.SharedKernel.Exceptions.DomainException("Author name is required.");
        }

        if (string.IsNullOrWhiteSpace(surname))
        {
            throw new Blogging.SharedKernel.Exceptions.DomainException("Author surname is required.");
        }

        Name = name.Trim();
        Surname = surname.Trim();
    }
}
