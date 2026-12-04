namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;

public record LocationResource(
    int Id,
    int? IncidentId,
    int ExpeditionId,
    int TouristId,
    string Latitude,
    string Longitude,
    DateTimeOffset RecordedAt,
    string ExpectedLatitude,
    string ExpectedLongitude,
    string Alerts,
    string Telemetry,
    string Wearables,
    int? UserId,
    double? DistanceFromRouteMeters,
    int? HeartRate,
    int? BloodOxygen,
    string? Connectivity,
    DateTimeOffset? LastSyncAt,
    object[] ActiveAlerts
);

public record SaveLocationResource(
    int? IncidentId,
    int? ExpeditionId,
    int? TouristId,
    int? UserId,
    string Latitude,
    string Longitude,
    DateTimeOffset? RecordedAt,
    DateTimeOffset? LastSyncAt,
    string? ExpectedLatitude,
    string? ExpectedLongitude,
    string? Alerts,
    string? Telemetry,
    string? Wearables,
    double? DistanceFromRouteMeters,
    int? HeartRate,
    int? BloodOxygen,
    string? Connectivity
);