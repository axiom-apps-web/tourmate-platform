using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Repositories;

public interface ITourScheduleRepository : IBaseRepository<TourSchedule>
{
    Task DeleteAllByTourIdAsync(TourId tourId, CancellationToken cancellationToken);
}