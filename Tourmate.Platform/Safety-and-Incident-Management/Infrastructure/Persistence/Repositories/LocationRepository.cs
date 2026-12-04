using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

public class LocationRepository(AppDbContext context) : BaseRepository<LocationRecord>(context), ILocationRepository
{
    public async Task<IEnumerable<LocationRecord>> FindFilteredAsync(int? incidentId, int? expeditionId, int? touristId, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<LocationRecord>().AsQueryable();
        if (incidentId.HasValue) query = query.Where(r => r.IncidentId == incidentId.Value);
        if (expeditionId.HasValue) query = query.Where(r => r.ExpeditionId == expeditionId.Value);
        if (touristId.HasValue) query = query.Where(r => r.TouristId == touristId.Value);
        return await query.OrderByDescending(r => r.RecordedAt).ToListAsync(cancellationToken);
    }
}