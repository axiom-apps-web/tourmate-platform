using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

public class TelemetryRecord : AggregateRoot, IAuditableEntity
{
    public TelemetryRecord() { RecordedAt = DateTimeOffset.UtcNow; }

    public TelemetryRecord(int? expeditionId, int? userId, int? heartRate, int? bloodOxygen,
        string? connectivity, double? distanceFromRouteMeters, DateTimeOffset? recordedAt)
    {
        if (expeditionId.HasValue && expeditionId.Value <= 0) throw new ArgumentException("Expedition ID must be greater than zero.", nameof(expeditionId));
        if (userId.HasValue && userId.Value <= 0) throw new ArgumentException("User ID must be greater than zero.", nameof(userId));
        if (heartRate.HasValue && (heartRate.Value < 1 || heartRate.Value > 300)) throw new ArgumentException("Heart rate must be between 1 and 300.", nameof(heartRate));
        if (bloodOxygen.HasValue && (bloodOxygen.Value < 0 || bloodOxygen.Value > 100)) throw new ArgumentException("Blood oxygen must be between 0 and 100.", nameof(bloodOxygen));
        if (distanceFromRouteMeters.HasValue && distanceFromRouteMeters.Value < 0) throw new ArgumentException("Distance from route must not be negative.", nameof(distanceFromRouteMeters));

        ExpeditionId = expeditionId;
        UserId = userId;
        HeartRate = heartRate;
        BloodOxygen = bloodOxygen;
        Connectivity = string.IsNullOrWhiteSpace(connectivity) ? null : connectivity.Trim().ToUpperInvariant();
        DistanceFromRouteMeters = distanceFromRouteMeters;
        RecordedAt = recordedAt ?? DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public int? ExpeditionId { get; private set; }
    public int? UserId { get; private set; }
    public int? HeartRate { get; private set; }
    public int? BloodOxygen { get; private set; }
    public string? Connectivity { get; private set; }
    public double? DistanceFromRouteMeters { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

