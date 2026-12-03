using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

public class Incident : AggregateRoot, IAuditableEntity
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        { "OPEN", "IN_REVIEW", "RESOLVED", "CLOSED" };
    private static readonly HashSet<string> AllowedSeverities = new(StringComparer.OrdinalIgnoreCase)
        { "LOW", "MEDIUM", "HIGH", "CRITICAL" };
    private static readonly HashSet<string> AllowedReporterRoles = new(StringComparer.OrdinalIgnoreCase)
        { "TOURIST", "GUIDE" };

    public Incident()
    {
        Uuid = string.Empty;
        Description = string.Empty;
        Status = "OPEN";
        Severity = "MEDIUM";
        ResolutionNote = string.Empty;
        ReporterRole = "TOURIST";
        ReportedAt = DateTimeOffset.UtcNow;
    }

    public Incident(string uuid, int activeTourId, int reportedByUserId, string description,
        double latitude, double longitude, DateTimeOffset reportedAt, string status,
        string severity, string resolutionNote, string reporterRole)
    {
        ValidateCore(uuid, activeTourId, reportedByUserId, description, latitude, longitude, status, severity, reporterRole);

        Uuid = uuid.Trim();
        ActiveTourId = activeTourId;
        ReportedByUserId = reportedByUserId;
        Description = description.Trim();
        Latitude = latitude;
        Longitude = longitude;
        ReportedAt = reportedAt;
        Status = Normalize(status, AllowedStatuses, "status");
        Severity = Normalize(severity, AllowedSeverities, "severity");
        ResolutionNote = NormalizeResolution(Status, resolutionNote);
        ReporterRole = Normalize(reporterRole, AllowedReporterRoles, "reporter role");
    }

    public int Id { get; private set; }
    public string Uuid { get; private set; }
    public int ActiveTourId { get; private set; }
    public int ReportedByUserId { get; private set; }
    public string Description { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public DateTimeOffset ReportedAt { get; private set; }
    public string Status { get; private set; }
    public string Severity { get; private set; }
    public string ResolutionNote { get; private set; }
    public string ReporterRole { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public void UpdateDetails(int activeTourId, int reportedByUserId, string description, double latitude, double longitude,
        string status, string severity, string resolutionNote, string reporterRole,
        DateTimeOffset reportedAt)
    {
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length < 3)
            throw new ArgumentException("The incident description must contain at least three characters.", nameof(description));
        if (activeTourId <= 0) throw new ArgumentException("A valid active tour ID is required.", nameof(activeTourId));
        if (reportedByUserId <= 0) throw new ArgumentException("A valid reporter user ID is required.", nameof(reportedByUserId));
        ValidateCoordinates(latitude, longitude);

        ActiveTourId = activeTourId;
        ReportedByUserId = reportedByUserId;

        var normalizedStatus = Normalize(status, AllowedStatuses, "status");
        var normalizedSeverity = Normalize(severity, AllowedSeverities, "severity");
        var normalizedReporterRole = Normalize(reporterRole, AllowedReporterRoles, "reporter role");
        ValidateStatusTransition(Status, normalizedStatus);

        Description = description.Trim();
        Latitude = latitude;
        Longitude = longitude;
        Status = normalizedStatus;
        Severity = normalizedSeverity;
        ResolutionNote = NormalizeResolution(normalizedStatus, resolutionNote);
        ReporterRole = normalizedReporterRole;
        ReportedAt = reportedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void ValidateCore(string uuid, int activeTourId, int reportedByUserId, string description,
        double latitude, double longitude, string status, string severity, string reporterRole)
    {
        if (string.IsNullOrWhiteSpace(uuid)) throw new ArgumentException("The incident UUID is required.", nameof(uuid));
        if (activeTourId <= 0) throw new ArgumentException("A valid active tour ID is required.", nameof(activeTourId));
        if (reportedByUserId <= 0) throw new ArgumentException("A valid reporter user ID is required.", nameof(reportedByUserId));

        if (string.IsNullOrWhiteSpace(description)
            || description.Trim().Length < 3)
            throw new ArgumentException("The incident description must contain at least three characters.", nameof(description));
        ValidateCoordinates(latitude, longitude);
        Normalize(status, AllowedStatuses, "status");
        Normalize(severity, AllowedSeverities, "severity");
        Normalize(reporterRole, AllowedReporterRoles, "reporter role");
    }

    private static void ValidateCoordinates(double latitude, double longitude)
    {
        if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude < -90 || latitude > 90)
            throw new ArgumentException("Latitude must be between -90 and 90.", nameof(latitude));
        if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude < -180 || longitude > 180)
            throw new ArgumentException("Longitude must be between -180 and 180.", nameof(longitude));
    }

    private static string Normalize(string value, HashSet<string> allowed, string field)
    {
        var normalized = (value ?? string.Empty).Trim().ToUpperInvariant();
        if (!allowed.Contains(normalized)) throw new ArgumentException($"Invalid {field}: {normalized}.", field);
        return normalized;
    }

    private static string NormalizeResolution(string status, string? resolutionNote)
    {
        var note = (resolutionNote ?? string.Empty).Trim();
        if ((status == "RESOLVED" || status == "CLOSED") && note.Length < 5)
            throw new ArgumentException("A resolution note of at least five characters is required.", nameof(resolutionNote));
        return note;
    }

    private static void ValidateStatusTransition(string current, string next)
    {
        if (current == next) return;
        if (current == "CLOSED") throw new ArgumentException("A closed incident cannot be reopened.", nameof(next));
        if (current == "RESOLVED" && next != "CLOSED")
            throw new ArgumentException("A resolved incident can only be closed.", nameof(next));
        if (next == "CLOSED" && current != "RESOLVED")
            throw new ArgumentException("An incident must be resolved before it can be closed.", nameof(next));
    }
}