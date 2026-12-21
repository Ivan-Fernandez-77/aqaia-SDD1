using EventPass.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Persistence;

public sealed class PilotDataSeeder
{
    public static async Task SeedAsync(EventPassDbContext dbContext, CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Activities.AnyAsync(cancellationToken))
        {
            return;
        }

        var yoga = Activity.Create(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Yoga", "Move and recharge");
        var english = Activity.Create(Guid.Parse("10000000-0000-0000-0000-000000000002"), "English", "Learn and grow");
        var tech = Activity.Create(Guid.Parse("10000000-0000-0000-0000-000000000003"), "Tech Q&A", "Share and connect");

        yoga.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000001"), yoga.Id, "Monday", "08:00"));
        yoga.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000002"), yoga.Id, "Monday", "18:00"));
        english.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000003"), english.Id, "Tuesday", "08:30"));
        english.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000004"), english.Id, "Tuesday", "18:00"));
        english.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000005"), english.Id, "Thursday", "08:30"));
        english.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000006"), english.Id, "Thursday", "18:00"));
        tech.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000007"), tech.Id, "Wednesday", "13:00"));
        tech.Sessions.Add(Session.Create(Guid.Parse("20000000-0000-0000-0000-000000000008"), tech.Id, "Wednesday", "15:00"));

        dbContext.Activities.AddRange(yoga, english, tech);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
