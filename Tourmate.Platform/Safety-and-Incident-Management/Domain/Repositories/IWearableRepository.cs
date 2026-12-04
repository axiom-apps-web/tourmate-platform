using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

public interface IWearableRepository : IBaseRepository<WearableRecord>
{
    Task<IEnumerable<WearableRecord>> FindByExpeditionIdAsync(int expeditionId, CancellationToken cancellationToken = default);
}

