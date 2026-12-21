namespace EventPass.Domain.Catalog;

public sealed class Activity
{
    public Guid Id { get; private init; }
    public required string Name { get; init; }
    public required string FixedDisplayContent { get; init; }

    public ICollection<Session> Sessions { get; } = new List<Session>();

    public static Activity Create(Guid id, string name, string fixedDisplayContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(fixedDisplayContent);

        return new Activity
        {
            Id = id,
            Name = name,
            FixedDisplayContent = fixedDisplayContent
        };
    }
}
