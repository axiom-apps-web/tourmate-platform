using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourMonitoring.Domain.Model.Aggregates;
using Tourmate.Platform.TourMonitoring.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourMonitoring.Domain.Repositories;

public interface IActiveTourRepository : IBaseRepository<ActiveTour>
{
    Task<bool> ExistsByGuideIdAndStartedAtOnUtcDayAsync(
        GuideId guideId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken = default);
}