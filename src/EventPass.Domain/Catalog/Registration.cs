namespace EventPass.Domain.Catalog;

public sealed class Registration
{
    public Guid Id { get; private init; }
    public required Guid SessionIdentity { get; init; }
    public string? AttendeeName { get; init; }
    public DateTimeOffset CreationOrder { get; init; }
    public byte[] ConcurrencyMetadata { get; init; } = [];

    public Session? Session { get; init; }

    public static Registration Create(Guid id, Guid sessionIdentity)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Registration identity is required.", nameof(id));
        }

        if (sessionIdentity == Guid.Empty)
        {
            throw new ArgumentException("Session identity is required.", nameof(sessionIdentity));
        }

        return new Registration
        {
            Id = id,
            SessionIdentity = sessionIdentity,
            CreationOrder = DateTimeOffset.UtcNow
        };
    }
}
