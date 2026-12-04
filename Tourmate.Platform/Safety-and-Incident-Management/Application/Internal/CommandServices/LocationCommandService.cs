using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.CommandServices;

public class LocationCommandService(
    ILocationRepository locationRepository,
    IIncidentRepository incidentRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<LocationRecord> HandleCreateAsync(
        int? incidentId, int expeditionId, int touristId,
        string latitude, string longitude, DateTimeOffset recordedAt,
        string expectedLatitude, string expectedLongitude,
        string alerts, string telemetry, string wearables,
        double? distanceFromRouteMeters = null,
        int? heartRate = null,
        int? bloodOxygen = null,
        string? connectivity = null,
        DateTimeOffset? lastSyncAt = null,
        CancellationToken cancellationToken = default)
    {
        await ValidateIncidentAsync(incidentId, cancellationToken);
        var record = new LocationRecord(
            incidentId, expeditionId, touristId, latitude, longitude,
            recordedAt, expectedLatitude, expectedLongitude, alerts, telemetry, wearables,
            distanceFromRouteMeters, heartRate, bloodOxygen, connectivity, lastSyncAt);

        await locationRepository.AddAsync(record, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return record;
    }

    public async Task<LocationRecord?> HandleUpdateAsync(
        int id, int? incidentId, int expeditionId, int touristId,
        string latitude, string longitude, DateTimeOffset recordedAt,
        string expectedLatitude, string expectedLongitude,
        string alerts, string telemetry, string wearables,
        double? distanceFromRouteMeters = null,
        int? heartRate = null,
        int? bloodOxygen = null,
        string? connectivity = null,
        DateTimeOffset? lastSyncAt = null,
        CancellationToken cancellationToken = default)
    {
        var record = await locationRepository.FindByIdAsync(id, cancellationToken);
        if (record == null) return null;

        await ValidateIncidentAsync(incidentId, cancellationToken);

        record.UpdateRecord(incidentId, expeditionId, touristId, latitude, longitude,
            recordedAt, expectedLatitude, expectedLongitude, alerts, telemetry, wearables,
            distanceFromRouteMeters, heartRate, bloodOxygen, connectivity, lastSyncAt);
        locationRepository.Update(record);
        await unitOfWork.CompleteAsync(cancellationToken);
        return record;
    }

    public async Task<bool> HandleDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var record = await locationRepository.FindByIdAsync(id, cancellationToken);
        if (record == null) return false;

        locationRepository.Remove(record);
        await unitOfWork.CompleteAsync(cancellationToken);
        return true;
    }

    private async Task ValidateIncidentAsync(int? incidentId, CancellationToken cancellationToken)
    {
        if (!incidentId.HasValue) return;
        var incident = await incidentRepository.FindByIdAsync(incidentId.Value, cancellationToken);
        if (incident == null)
            throw new ArgumentException($"Incident {incidentId.Value} does not exist.", nameof(incidentId));
    }
}