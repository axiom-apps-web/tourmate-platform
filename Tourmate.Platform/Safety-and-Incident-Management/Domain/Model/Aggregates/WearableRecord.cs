using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

public class WearableRecord : AggregateRoot, IAuditableEntity
{
    public WearableRecord() { DeviceSerial = string.Empty; Status = "ACTIVE"; LastSyncedAt = DateTimeOffset.UtcNow; }

    public WearableRecord(int? expeditionId, int? userId, string deviceSerial, int? batteryLevel,
        string? status, DateTimeOffset? lastSyncedAt)
    {
        if (expeditionId.HasValue && expeditionId.Value <= 0) throw new ArgumentException("Expedition ID must be greater than zero.", nameof(expeditionId));
        if (userId.HasValue && userId.Value <= 0) throw new ArgumentException("User ID must be greater than zero.", nameof(userId));
        if (string.IsNullOrWhiteSpace(deviceSerial) || deviceSerial.Trim().Length > 120)
            throw new ArgumentException("Device serial must contain 1 to 120 characters.", nameof(deviceSerial));
        if (batteryLevel.HasValue && (batteryLevel.Value < 0 || batteryLevel.Value > 100))
            throw new ArgumentException("Battery level must be between 0 and 100.", nameof(batteryLevel));

        ExpeditionId = expeditionId;
        UserId = userId;
        DeviceSerial = deviceSerial.Trim();
        BatteryLevel = batteryLevel;
        Status = string.IsNullOrWhiteSpace(status) ? "ACTIVE" : status.Trim().ToUpperInvariant();
        LastSyncedAt = lastSyncedAt ?? DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public int? ExpeditionId { get; private set; }
    public int? UserId { get; private set; }
    public string DeviceSerial { get; private set; }
    public int? BatteryLevel { get; private set; }
    public string Status { get; private set; }
    public DateTimeOffset LastSyncedAt { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

