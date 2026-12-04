using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

public class SafetyAlertRepository(AppDbContext context) : BaseRepository<SafetyAlert>(context), ISafetyAlertRepository
{
    public async Task<IEnumerable<SafetyAlert>> FindFilteredAsync(int? expeditionId, string? status, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<SafetyAlert>().AsQueryable();
        if (expeditionId.HasValue) query = query.Where(a => a.ExpeditionId == expeditionId.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Status.ToUpper() == normalized);
        }
        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync(cancellationToken);
    }
}

