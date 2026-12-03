using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Infrastructure.Persistence.Repositories;

public class IncidentRepository(AppDbContext context) : BaseRepository<Incident>(context), IIncidentRepository
{
    public async Task<IEnumerable<Incident>> FindByActiveTourIdAsync(int activeTourId, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Incident>()
            .Where(i => i.ActiveTourId == activeTourId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Incident?> FindByUuidAsync(string uuid, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Incident>()
            .FirstOrDefaultAsync(i => i.Uuid == uuid, cancellationToken);
    }

    public async Task<IEnumerable<Incident>> FindFilteredAsync(int? activeTourId, string? status, string? severity, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Incident>().AsQueryable();
        if (activeTourId.HasValue) query = query.Where(i => i.ActiveTourId == activeTourId.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToUpperInvariant();
            query = query.Where(i => i.Status.ToUpper() == normalizedStatus);
        }
        if (!string.IsNullOrWhiteSpace(severity))
        {
            var normalizedSeverity = severity.Trim().ToUpperInvariant();
            query = query.Where(i => i.Severity.ToUpper() == normalizedSeverity);
        }
        return await query.OrderByDescending(i => i.ReportedAt).ToListAsync(cancellationToken);
    }
}