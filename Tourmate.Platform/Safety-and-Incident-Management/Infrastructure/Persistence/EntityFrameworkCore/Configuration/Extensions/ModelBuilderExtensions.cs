using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplySafetyAndIncidentManagementConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Incident>().HasKey(i => i.Id);
        builder.Entity<Incident>().Property(i => i.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Incident>().Property(i => i.Uuid).IsRequired();
        builder.Entity<Incident>().HasIndex(i => i.Uuid).IsUnique();
        builder.Entity<Incident>().HasIndex(i => i.ActiveTourId);
        builder.Entity<Incident>().Property(i => i.ActiveTourId).IsRequired();
        builder.Entity<Incident>().Property(i => i.ReportedByUserId).IsRequired();
        builder.Entity<Incident>().Property(i => i.Description).IsRequired();
        builder.Entity<Incident>().Property(i => i.Latitude).IsRequired();
        builder.Entity<Incident>().Property(i => i.Longitude).IsRequired();
        builder.Entity<Incident>().Property(i => i.ReportedAt).IsRequired();
        builder.Entity<Incident>().Property(i => i.Status).IsRequired();
        builder.Entity<Incident>().Property(i => i.Severity).IsRequired();
        builder.Entity<Incident>().Property(i => i.ResolutionNote).IsRequired(false);
        builder.Entity<Incident>().Property(i => i.ReporterRole).IsRequired();

        builder.Entity<LocationRecord>().HasKey(l => l.Id);
        builder.Entity<LocationRecord>().Property(l => l.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<LocationRecord>().Property(l => l.IncidentId).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.ExpeditionId).IsRequired();
        builder.Entity<LocationRecord>().Property(l => l.TouristId).IsRequired();
        builder.Entity<LocationRecord>().Property(l => l.Latitude).IsRequired();
        builder.Entity<LocationRecord>().Property(l => l.Longitude).IsRequired();
        builder.Entity<LocationRecord>().Property(l => l.RecordedAt).IsRequired();
        builder.Entity<LocationRecord>().Property(l => l.ExpectedLatitude).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.ExpectedLongitude).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.Alerts).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.Telemetry).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.Wearables).IsRequired(false);

        builder.Entity<LocationRecord>()
            .HasOne<Incident>()
            .WithMany()
            .HasForeignKey(l => l.IncidentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<SafetyAlert>().HasKey(a => a.Id);
        builder.Entity<SafetyAlert>().Property(a => a.Id).ValueGeneratedOnAdd();
        builder.Entity<SafetyAlert>().Property(a => a.Type).IsRequired().HasMaxLength(32);
        builder.Entity<SafetyAlert>().Property(a => a.Status).IsRequired().HasMaxLength(32);
        builder.Entity<SafetyAlert>().Property(a => a.Message).IsRequired().HasMaxLength(500);
        builder.Entity<SafetyAlert>().HasIndex(a => a.ExpeditionId);
        builder.Entity<SafetyAlert>().HasIndex(a => a.Status);

        builder.Entity<TelemetryRecord>().HasKey(t => t.Id);
        builder.Entity<TelemetryRecord>().Property(t => t.Id).ValueGeneratedOnAdd();
        builder.Entity<TelemetryRecord>().Property(t => t.RecordedAt).IsRequired();
        builder.Entity<TelemetryRecord>().HasIndex(t => t.ExpeditionId);

        builder.Entity<WearableRecord>().HasKey(w => w.Id);
        builder.Entity<WearableRecord>().Property(w => w.Id).ValueGeneratedOnAdd();
        builder.Entity<WearableRecord>().Property(w => w.DeviceSerial).IsRequired().HasMaxLength(120);
        builder.Entity<WearableRecord>().Property(w => w.Status).IsRequired().HasMaxLength(32);
        builder.Entity<WearableRecord>().HasIndex(w => w.ExpeditionId);

        builder.Entity<LocationRecord>().Property(l => l.UserId).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.DistanceFromRouteMeters).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.HeartRate).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.BloodOxygen).IsRequired(false);
        builder.Entity<LocationRecord>().Property(l => l.Connectivity).IsRequired(false).HasMaxLength(32);
        builder.Entity<LocationRecord>().Property(l => l.LastSyncAt).IsRequired(false);
    }
}
