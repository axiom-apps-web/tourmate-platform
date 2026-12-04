namespace Tourmate.Platform.SafetyAndIncidentManagement.Application;

public sealed record EvaluatedSafetyAlert(string Type, string Status, string Message);

public static class SafetyAlertEvaluator
{
    public const double RouteDeviationThresholdMeters = 500;
    public const int MaxHeartRate = 120;
    public const int MinHeartRate = 40;
    public const int MinBloodOxygen = 90;

    public static IReadOnlyList<EvaluatedSafetyAlert> Evaluate(double? distanceFromRouteMeters, int? heartRate,
        int? bloodOxygen, string? connectivity, DateTimeOffset? lastSyncAt, DateTimeOffset now)
    {
        var alerts = new List<EvaluatedSafetyAlert>();
        if (distanceFromRouteMeters.HasValue && distanceFromRouteMeters.Value > RouteDeviationThresholdMeters)
            alerts.Add(new EvaluatedSafetyAlert("ROUTE_DEVIATION", "ACTIVE",
                $"Route deviation of {distanceFromRouteMeters.Value:F1} m exceeds 500 m limit"));

        var criticalHeartRate = heartRate.HasValue && (heartRate.Value >= MaxHeartRate || heartRate.Value <= MinHeartRate);
        var criticalOxygen = bloodOxygen.HasValue && bloodOxygen.Value < MinBloodOxygen;
        if (criticalHeartRate || criticalOxygen)
            alerts.Add(new EvaluatedSafetyAlert("HEALTH_CRITICAL", "ACTIVE",
                $"Critical vital signs detected (heartRate={heartRate?.ToString() ?? ""}, bloodOxygen={bloodOxygen?.ToString() ?? ""})"));

        var disconnected = string.Equals(connectivity, "DISCONNECTED", StringComparison.OrdinalIgnoreCase);
        var staleSync = lastSyncAt.HasValue && now - lastSyncAt.Value > TimeSpan.FromMinutes(5);
        if (disconnected || staleSync)
            alerts.Add(new EvaluatedSafetyAlert("COMMUNICATION_LOST", "ACTIVE",
                "Communication lost or sync delayed beyond 5 minutes"));

        return alerts;
    }
}

