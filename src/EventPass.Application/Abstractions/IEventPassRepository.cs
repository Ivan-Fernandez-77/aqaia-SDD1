using EventPass.Domain.Catalog;

namespace EventPass.Application.Abstractions;

public interface IEventPassRepository
{
    Task<IReadOnlyCollection<Activity>> GetActivitiesAsync(CancellationToken cancellationToken);
}
