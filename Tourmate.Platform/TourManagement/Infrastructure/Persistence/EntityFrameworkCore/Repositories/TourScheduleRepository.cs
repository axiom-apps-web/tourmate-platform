using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class TourScheduleRepository(AppDbContext context)
: BaseRepository<TourSchedule>(context), ITourScheduleRepository
{
    public override async Task<TourSchedule?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TourSchedule>()
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public override async Task<TourSchedule?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TourSchedule>()
            .AsNoTracking()
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public override async Task<IEnumerable<TourSchedule>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TourSchedule>()
            .Include(t => t.Participants)
            .ToListAsync(cancellationToken);
    }

    public override async Task<IEnumerable<TourSchedule>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TourSchedule>()
            .AsNoTracking()
            .Include(t => t.Participants)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAllByTourIdAsync(TourId tourId, CancellationToken cancellationToken)
    {
        var schedules = await Context.Set<TourSchedule>()
            .Where(t => t.TourId == tourId)
            .ToListAsync(cancellationToken);
        
        Context.Set<TourSchedule>().RemoveRange(schedules);
    }
}