using EventPass.Domain.Catalog;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.IntegrationTests;

public sealed class PersistenceFoundationTests
{
    [Fact]
    public void DbContextDefinesThreeRequiredSets()
    {
        var options = new DbContextOptionsBuilder<EventPassDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EventPassTests;Integrated Security=true")
            .Options;

        using var dbContext = new EventPassDbContext(options);

        Assert.NotNull(dbContext.Activities);
        Assert.NotNull(dbContext.Sessions);
        Assert.NotNull(dbContext.Registrations);
    }

    [Fact]
    public void RegistrationListCanRepresentDuplicateNamesAsSeparateRecords()
    {
        var sessionId = Guid.NewGuid();
        var registrations = new[]
        {
            Registration.Create(Guid.NewGuid(), sessionId),
            Registration.Create(Guid.NewGuid(), sessionId)
        };

        Assert.Equal(2, registrations.Length);
        Assert.Equal(2, registrations.Select(x => x.Id).Distinct().Count());
    }
}
