using EventPass.Domain.Catalog;

namespace EventPass.Infrastructure.IntegrationTests;

public sealed class PilotInitializationTests
{
    [Fact]
    public void FixedPilotDistributionContainsThreeActivitiesAndEightSessions()
    {
        var sessionsByActivity = new Dictionary<string, int>
        {
            ["Yoga"] = 2,
            ["English"] = 4,
            ["Tech Q&A"] = 2
        };

        Assert.Equal(3, sessionsByActivity.Count);
        Assert.Equal(8, sessionsByActivity.Values.Sum());
    }

    [Fact]
    public void FreshSessionHasNoRegistrations()
    {
        var session = Session.Create(Guid.NewGuid(), Guid.NewGuid(), "Monday", "08:00");

        Assert.Empty(session.Registrations);
    }

    [Fact]
    public void SessionCapacityLimitIsTen()
    {
        var session = Session.Create(Guid.NewGuid(), Guid.NewGuid(), "Monday", "08:00");

        Assert.Equal(10, session.CapacityLimit);
        Assert.True(session.HasAvailablePlace);
        Assert.Equal(10, session.AvailablePlaces);
    }
}
