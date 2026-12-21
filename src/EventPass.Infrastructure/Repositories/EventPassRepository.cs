using EventPass.Application.Abstractions;
using EventPass.Domain.Catalog;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Repositories;

public sealed class EventPassRepository(EventPassDbContext dbContext) : IEventPassRepository
{
    public async Task<IReadOnlyCollection<Activity>> GetActivitiesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Activities
            .AsNoTracking()
            .Include(x => x.Sessions)
            .ThenInclude(x => x.Registrations)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
}
