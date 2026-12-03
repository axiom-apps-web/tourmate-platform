using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

public interface ILocationRepository : IBaseRepository<LocationRecord>
{
    Task<IEnumerable<LocationRecord>> FindFilteredAsync(int? incidentId, int? expeditionId, int? touristId, CancellationToken cancellationToken = default);
}