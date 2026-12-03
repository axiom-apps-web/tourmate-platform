using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

public interface ITelemetryRepository : IBaseRepository<TelemetryRecord>
{
    Task<IEnumerable<TelemetryRecord>> FindByExpeditionIdAsync(int expeditionId, CancellationToken cancellationToken = default);
}

