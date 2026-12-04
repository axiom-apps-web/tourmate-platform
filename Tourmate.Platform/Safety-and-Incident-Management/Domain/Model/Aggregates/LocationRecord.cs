using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

public class LocationRecord : AggregateRoot, IAuditableEntity
{
    public LocationRecord()
    {
        Latitude = string.Empty;
        Longitude = string.Empty;
        RecordedAt = DateTimeOffset.UtcNow;
        ExpectedLatitude = string.Empty;
        ExpectedLongitude = string.Empty;
        Alerts = string.Empty;
        Telemetry = string.Empty;
        Wearables = string.Empty;
    }

    public LocationRecord(
        int? incidentId,
        int expeditionId,
        int? userId,
        string latitude,
        string longitude,
        DateTimeOffset recordedAt,
        string expectedLatitude,
        string expectedLongitude,
        string alerts,
        string telemetry,
        string wearables,
        double? distanceFromRouteMeters,
        int? heartRate,
        int? bloodOxygen,
        string? connectivity,
        DateTimeOffset? lastSyncAt)
    {
        Validate(expeditionId, userId ?? 0, incidentId, latitude, longitude, expectedLatitude, expectedLongitude);
        if (distanceFromRouteMeters.HasValue && distanceFromRouteMeters.Value < 0)
            throw new ArgumentException("Distance from route must not be negative.", nameof(distanceFromRouteMeters));
        if (heartRate.HasValue && heartRate.Value <= 0)
            throw new ArgumentException("Heart rate must be positive.", nameof(heartRate));
        if (bloodOxygen.HasValue && (bloodOxygen.Value < 0 || bloodOxygen.Value > 100))
            throw new ArgumentException("Blood oxygen must be between 0 and 100.", nameof(bloodOxygen));

        IncidentId = incidentId;
        ExpeditionId = expeditionId;
        TouristId = userId ?? 0;
        Latitude = latitude.Trim();
        Longitude = longitude.Trim();
        RecordedAt = recordedAt;
        ExpectedLatitude = (expectedLatitude ?? string.Empty).Trim();
        ExpectedLongitude = (expectedLongitude ?? string.Empty).Trim();
        Alerts = alerts ?? string.Empty;
        Telemetry = telemetry ?? string.Empty;
        Wearables = wearables ?? string.Empty;
        UserId = userId;
        DistanceFromRouteMeters = distanceFromRouteMeters;
        HeartRate = heartRate;
        BloodOxygen = bloodOxygen;
        Connectivity = string.IsNullOrWhiteSpace(connectivity) ? null : connectivity.Trim().ToUpperInvariant();
        LastSyncAt = lastSyncAt ?? recordedAt;
    }

    public int Id { get; private set; }
    public int? IncidentId { get; private set; }
    public int ExpeditionId { get; private set; }
    public int TouristId { get; private set; }
    public string Latitude { get; private set; }
    public string Longitude { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
    public string ExpectedLatitude { get; private set; }
    public string ExpectedLongitude { get; private set; }
    public string Alerts { get; private set; }
    public string Telemetry { get; private set; }
    public string Wearables { get; private set; }
    public int? UserId { get; private set; }
    public double? DistanceFromRouteMeters { get; private set; }
    public int? HeartRate { get; private set; }
    public int? BloodOxygen { get; private set; }
    public string? Connectivity { get; private set; }
    public DateTimeOffset? LastSyncAt { get; private set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public void UpdateRecord(
        int? incidentId,
        int expeditionId,
        int touristId,
        string latitude,
        string longitude,
        DateTimeOffset recordedAt,
        string expectedLatitude,
        string expectedLongitude,
        string alerts,
        string telemetry,
        string wearables,
        double? distanceFromRouteMeters,
        int? heartRate,
        int? bloodOxygen,
        string? connectivity,
        DateTimeOffset? lastSyncAt)
    {
        Validate(expeditionId, touristId, incidentId, latitude, longitude, expectedLatitude, expectedLongitude);
        IncidentId = incidentId;
        ExpeditionId = expeditionId;
        TouristId = touristId;
        UserId = touristId;
        Latitude = latitude.Trim();
        Longitude = longitude.Trim();
        RecordedAt = recordedAt;
        ExpectedLatitude = (expectedLatitude ?? string.Empty).Trim();
        ExpectedLongitude = (expectedLongitude ?? string.Empty).Trim();
        Alerts = alerts ?? string.Empty;
        Telemetry = telemetry ?? string.Empty;
        Wearables = wearables ?? string.Empty;
        DistanceFromRouteMeters = distanceFromRouteMeters;
        HeartRate = heartRate;
        BloodOxygen = bloodOxygen;
        Connectivity = string.IsNullOrWhiteSpace(connectivity) ? null : connectivity.Trim().ToUpperInvariant();
        LastSyncAt = lastSyncAt ?? recordedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void Validate(int expeditionId, int touristId, int? incidentId,
        string latitude, string longitude, string? expectedLatitude, string? expectedLongitude)
    {
        if (expeditionId < 0) throw new ArgumentException("Expedition ID must not be negative.", nameof(expeditionId));
        if (touristId < 0) throw new ArgumentException("Tourist ID must not be negative.", nameof(touristId));
        if (incidentId.HasValue && incidentId.Value <= 0) throw new ArgumentException("Incident ID must be greater than zero.", nameof(incidentId));
        ValidateCoordinate(latitude, "Latitude", -90, 90);
        ValidateCoordinate(longitude, "Longitude", -180, 180);
        if (!string.IsNullOrWhiteSpace(expectedLatitude)) ValidateCoordinate(expectedLatitude, "ExpectedLatitude", -90, 90);
        if (!string.IsNullOrWhiteSpace(expectedLongitude)) ValidateCoordinate(expectedLongitude, "ExpectedLongitude", -180, 180);
    }

    private static void ValidateCoordinate(string value, string fieldName, double minimum, double maximum)
    {
        if (!double.TryParse(value, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var coordinate)
            || double.IsNaN(coordinate) || double.IsInfinity(coordinate)
            || coordinate < minimum || coordinate > maximum)
            throw new ArgumentException($"{fieldName} must be a valid coordinate between {minimum} and {maximum}.", fieldName);
    }
}