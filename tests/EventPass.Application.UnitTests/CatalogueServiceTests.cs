using EventPass.Application.Abstractions;
using EventPass.Application.Catalogue;
using EventPass.Domain.Catalog;

namespace EventPass.Application.UnitTests;

public sealed class CatalogueServiceTests
{
    [Fact]
    public async Task CatalogueOrdersActivitiesAndReportsSessionOccupancy()
    {
        var session = Session.Create(Guid.NewGuid(), Guid.NewGuid(), "Monday", "08:00");
        session.Registrations.Add(Registration.Create(Guid.NewGuid(), session.Id));
        var activity = Activity.Create(Guid.NewGuid(), "Yoga", "Move and recharge");
        activity.Sessions.Add(session);
        var repository = new StubRepository([activity]);
        var service = new CatalogueService(repository);

        var catalogue = await service.GetActivitiesAsync(CancellationToken.None);
        var result = Assert.Single(catalogue);
        var resultSession = Assert.Single(result.Sessions);

        Assert.Equal("Yoga", result.Name);
        Assert.Equal(1, resultSession.RegistrationCount);
        Assert.Equal(9, resultSession.CapacityLimit - resultSession.RegistrationCount);
    }

    private sealed class StubRepository(IReadOnlyCollection<Activity> activities)
        : IEventPassRepository
    {
        public Task<IReadOnlyCollection<Activity>> GetActivitiesAsync(
            CancellationToken cancellationToken)
        {
            return Task.FromResult(activities);
        }
    }
}
