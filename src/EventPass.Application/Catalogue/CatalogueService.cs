using EventPass.Application.Abstractions;

namespace EventPass.Application.Catalogue;

public sealed class CatalogueService(IEventPassRepository repository)
{
    public async Task<IReadOnlyCollection<CatalogueActivityDto>> GetActivitiesAsync(
        CancellationToken cancellationToken)
    {
        var activities = await repository.GetActivitiesAsync(cancellationToken);

        var activityOrder = new Dictionary<string, int>
        {
            ["Yoga"] = 1,
            ["English"] = 2,
            ["Tech Q&A"] = 3
        };
        var weekdayOrder = new Dictionary<string, int>
        {
            ["Monday"] = 1,
            ["Tuesday"] = 2,
            ["Wednesday"] = 3,
            ["Thursday"] = 4,
            ["Friday"] = 5
        };

        return activities
            .Select(activity => new CatalogueActivityDto(
                activity.Id,
                activity.Name,
                activity.FixedDisplayContent,
                activity.Sessions
                    .Select(session => new CatalogueSessionDto(
                        session.Id,
                        session.ActivityIdentity,
                        session.Weekday,
                        session.StartTime,
                        session.CapacityLimit,
                        session.Registrations.Count))
                    .OrderBy(session => weekdayOrder.GetValueOrDefault(session.Weekday, 6))
                    .ThenBy(session => session.StartTime)
                    .ToArray()))
            .OrderBy(activity => activityOrder.GetValueOrDefault(activity.Name, 4))
            .ToArray();
    }
}
