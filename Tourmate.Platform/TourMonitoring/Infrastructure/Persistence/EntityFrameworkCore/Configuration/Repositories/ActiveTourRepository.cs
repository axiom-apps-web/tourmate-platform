using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.TourMonitoring.Domain.Model.Aggregates;
using Tourmate.Platform.TourMonitoring.Domain.Model.ValueObjects;
using Tourmate.Platform.TourMonitoring.Domain.Repositories;

namespace Tourmate.Platform.TourMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;


/// <summary>
///     Represents the active tour repository in the TourMonitoring Platform.
/// </summary>
/// <param name="context">
///     The <see cref="AppDbContext" /> to use.
/// </param>
public class ActiveTourRepository(AppDbContext context) : BaseRepository<ActiveTour>(context), IActiveTourRepository
{
    public async Task<bool> ExistsByGuideIdAndStartedAtOnUtcDayAsync(
        GuideId guideId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken = default)
    {
        var dayStart = new DateTimeOffset(startedAt.UtcDateTime.Date, TimeSpan.Zero);
        var nextDayStart = dayStart.AddDays(1);

        return await Context.Set<ActiveTour>()
            .AnyAsync(activeTour =>
                    activeTour.GuideId == guideId &&
                    activeTour.StartedAt >= dayStart &&
                    activeTour.StartedAt < nextDayStart,
                cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<ActiveTour?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<ActiveTour>()
            .FirstOrDefaultAsync(activeTour => activeTour.Id == id, cancellationToken);
    }
    

    /// <inheritdoc />
    public override async Task<ActiveTour?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<ActiveTour>()
            .AsNoTracking()
            .FirstOrDefaultAsync(activeTour => activeTour.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<IEnumerable<ActiveTour>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<ActiveTour>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<IEnumerable<ActiveTour>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<ActiveTour>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}