using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

public interface ISafetyAlertRepository : IBaseRepository<SafetyAlert>
{
    Task<IEnumerable<SafetyAlert>> FindFilteredAsync(int? expeditionId, string? status, CancellationToken cancellationToken = default);
}

