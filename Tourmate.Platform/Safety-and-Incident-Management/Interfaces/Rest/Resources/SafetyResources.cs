namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;

public record CreateAlertResource(int? ExpeditionId, int? UserId, int? IncidentId, string Type, string Message);
public record AlertResource(int Id, int? ExpeditionId, int? UserId, int? IncidentId, string Type, string Status, string Message, DateTimeOffset? AcknowledgedAt, DateTimeOffset? ResolvedAt);

public record CreateTelemetryResource(int? ExpeditionId, int? UserId, int? HeartRate, int? BloodOxygen, string? Connectivity, double? DistanceFromRouteMeters, DateTimeOffset? RecordedAt);
public record TelemetryResource(int Id, int? ExpeditionId, int? UserId, int? HeartRate, int? BloodOxygen, string? Connectivity, double? DistanceFromRouteMeters, DateTimeOffset RecordedAt);

public record CreateWearableResource(int? ExpeditionId, int? UserId, string DeviceSerial, int? BatteryLevel, string? Status, DateTimeOffset? LastSyncedAt);
public record WearableResource(int Id, int? ExpeditionId, int? UserId, string DeviceSerial, int? BatteryLevel, string Status, DateTimeOffset LastSyncedAt);

