using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

public class WearableRepository(AppDbContext context) : BaseRepository<WearableRecord>(context), IWearableRepository
{
    public async Task<IEnumerable<WearableRecord>> FindByExpeditionIdAsync(int expeditionId, CancellationToken cancellationToken = default)
        => await Context.Set<WearableRecord>().Where(w => w.ExpeditionId == expeditionId).OrderBy(w => w.DeviceSerial).ToListAsync(cancellationToken);
}

