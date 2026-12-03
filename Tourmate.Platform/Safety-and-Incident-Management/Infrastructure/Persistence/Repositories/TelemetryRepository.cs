using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

public class TelemetryRepository(AppDbContext context) : BaseRepository<TelemetryRecord>(context), ITelemetryRepository
{
    public async Task<IEnumerable<TelemetryRecord>> FindByExpeditionIdAsync(int expeditionId, CancellationToken cancellationToken = default)
        => await Context.Set<TelemetryRecord>().Where(t => t.ExpeditionId == expeditionId).OrderByDescending(t => t.RecordedAt).ToListAsync(cancellationToken);
}

