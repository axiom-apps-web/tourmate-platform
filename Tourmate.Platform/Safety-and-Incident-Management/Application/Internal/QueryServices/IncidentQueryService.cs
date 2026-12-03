using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.QueryServices;

public class IncidentQueryService(IIncidentRepository incidentRepository)
{
    public async Task<IEnumerable<Incident>> HandleGetAllAsync(CancellationToken cancellationToken)
    {
        return await incidentRepository.ListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Incident>> HandleGetByActiveTourIdAsync(int activeTourId, CancellationToken cancellationToken)
    {
        return await incidentRepository.FindByActiveTourIdAsync(activeTourId, cancellationToken);
    }

    public async Task<Incident?> HandleGetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await incidentRepository.FindByIdAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<Incident>> HandleGetFilteredAsync(int? activeTourId, string? status, string? severity, CancellationToken cancellationToken)
    {
        return await incidentRepository.FindFilteredAsync(activeTourId, status, severity, cancellationToken);
    }

    public async Task<Incident?> HandleGetByUuidAsync(string uuid, CancellationToken cancellationToken)
    {
        return await incidentRepository.FindByUuidAsync(uuid, cancellationToken);
    }
}