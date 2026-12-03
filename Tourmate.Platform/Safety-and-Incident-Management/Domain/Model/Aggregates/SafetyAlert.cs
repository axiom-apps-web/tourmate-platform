using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;

public class SafetyAlert : AggregateRoot, IAuditableEntity
{
    public SafetyAlert() { Message = string.Empty; Type = "INCIDENT"; Status = "ACTIVE"; }

    public SafetyAlert(int? expeditionId, int? userId, int? incidentId, string type, string message)
    {
        if (expeditionId.HasValue && expeditionId.Value <= 0) throw new ArgumentException("Expedition ID must be greater than zero.", nameof(expeditionId));
        if (userId.HasValue && userId.Value <= 0) throw new ArgumentException("User ID must be greater than zero.", nameof(userId));
        if (incidentId.HasValue && incidentId.Value <= 0) throw new ArgumentException("Incident ID must be greater than zero.", nameof(incidentId));
        if (string.IsNullOrWhiteSpace(message) || message.Trim().Length > 500) throw new ArgumentException("Alert message must contain 1 to 500 characters.", nameof(message));

        var normalizedType = (type ?? string.Empty).Trim().ToUpperInvariant();
        if (!new[] { "ROUTE_DEVIATION", "HEALTH_CRITICAL", "COMMUNICATION_LOST", "INCIDENT" }.Contains(normalizedType))
            throw new ArgumentException("Invalid alert type.", nameof(type));

        ExpeditionId = expeditionId;
        UserId = userId;
        IncidentId = incidentId;
        Type = normalizedType;
        Status = "ACTIVE";
        Message = message.Trim();
    }

    public int Id { get; private set; }
    public int? ExpeditionId { get; private set; }
    public int? UserId { get; private set; }
    public int? IncidentId { get; private set; }
    public string Type { get; private set; }
    public string Status { get; private set; }
    public string Message { get; private set; }
    public DateTimeOffset? AcknowledgedAt { get; private set; }
    public DateTimeOffset? ResolvedAt { get; private set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    public void Acknowledge()
    {
        if (Status == "RESOLVED") throw new InvalidOperationException("A resolved alert cannot be acknowledged.");
        if (Status == "ACKNOWLEDGED") return;
        Status = "ACKNOWLEDGED";
        AcknowledgedAt = DateTimeOffset.UtcNow;
        UpdatedAt = AcknowledgedAt;
    }

    public void Resolve()
    {
        if (Status == "RESOLVED") return;
        Status = "RESOLVED";
        ResolvedAt = DateTimeOffset.UtcNow;
        AcknowledgedAt ??= ResolvedAt;
        UpdatedAt = ResolvedAt;
    }
}

