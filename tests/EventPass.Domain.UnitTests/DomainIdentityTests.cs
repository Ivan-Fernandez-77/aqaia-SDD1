using EventPass.Domain.Catalog;

namespace EventPass.Domain.UnitTests;

public sealed class DomainIdentityTests
{
    [Fact]
    public void ActivityAndSessionUseIndependentFixedIdentity()
    {
        var activityId = Guid.NewGuid();
        var activity = Activity.Create(activityId, "Yoga", "Move and recharge");
        var session = Session.Create(Guid.NewGuid(), activityId, "Monday", "08:00");

        Assert.Equal(activityId, activity.Id);
        Assert.Equal(activityId, session.ActivityIdentity);
        Assert.Equal(10, session.CapacityLimit);
    }

    [Fact]
    public void DuplicateAttendeeNamesRemainIndependentRegistrations()
    {
        var sessionId = Guid.NewGuid();
        var first = Registration.Create(Guid.NewGuid(), sessionId);
        var second = Registration.Create(Guid.NewGuid(), sessionId);

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(first.SessionIdentity, second.SessionIdentity);
    }
}
