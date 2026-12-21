using EventPass.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Persistence;

public sealed class EventPassDbContext(DbContextOptions<EventPassDbContext> options)
    : DbContext(options)
{
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var activity = modelBuilder.Entity<Activity>();
        activity.ToTable("Activities");
        activity.HasKey(x => x.Id);
        activity.Property(x => x.Name).IsRequired();
        activity.Property(x => x.FixedDisplayContent).IsRequired();
        activity.HasMany(x => x.Sessions)
            .WithOne(x => x.Activity)
            .HasForeignKey(x => x.ActivityIdentity)
            .OnDelete(DeleteBehavior.Restrict);

        var session = modelBuilder.Entity<Session>();
        session.ToTable("Sessions");
        session.HasKey(x => x.Id);
        session.Property(x => x.Weekday).IsRequired();
        session.Property(x => x.StartTime).IsRequired();
        session.Property(x => x.CapacityLimit).IsRequired();
        session.ToTable(t => t.HasCheckConstraint("CK_Sessions_CapacityLimit", "[CapacityLimit] = 10"));
        session.HasIndex(x => new { x.ActivityIdentity, x.Weekday, x.StartTime }).IsUnique();
        session.HasMany(x => x.Registrations)
            .WithOne(x => x.Session)
            .HasForeignKey(x => x.SessionIdentity)
            .OnDelete(DeleteBehavior.Cascade);

        var registration = modelBuilder.Entity<Registration>();
        registration.ToTable("Registrations");
        registration.HasKey(x => x.Id);
        registration.Property(x => x.AttendeeName);
        registration.Property(x => x.CreationOrder).IsRequired();
        registration.Property(x => x.ConcurrencyMetadata)
            .IsRowVersion();
    }
}
