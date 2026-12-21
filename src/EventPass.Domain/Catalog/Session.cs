namespace EventPass.Domain.Catalog;

public sealed class Session
{
    public Guid Id { get; private init; }
    public required Guid ActivityIdentity { get; init; }
    public required string Weekday { get; init; }
    public required string StartTime { get; init; }
    public int CapacityLimit { get; private init; } = 10;

    public Activity? Activity { get; init; }
    public ICollection<Registration> Registrations { get; } = new List<Registration>();

    public int AvailablePlaces => Math.Max(0, CapacityLimit - Registrations.Count);

    public bool HasAvailablePlace => Registrations.Count < CapacityLimit;

    public static Session Create(Guid id, Guid activityIdentity, string weekday, string startTime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(weekday);
        ArgumentException.ThrowIfNullOrWhiteSpace(startTime);

        return new Session
        {
            Id = id,
            ActivityIdentity = activityIdentity,
            Weekday = weekday,
            StartTime = startTime,
            CapacityLimit = 10
        };
    }
}
