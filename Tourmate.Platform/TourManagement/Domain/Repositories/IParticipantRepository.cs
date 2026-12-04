using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Repositories;

/// <summary>
///     Repository contract for managing <see cref="Participant" /> entities.
/// </summary>
public interface IParticipantRepository : IBaseRepository<Participant>
{
    /// <summary>
    ///     Lists all participants registered in a specific tour schedule without change tracking.
    /// </summary>
    Task<IEnumerable<Participant>> FindAllByTourScheduleIdAsNoTrackingAsync(
        TourScheduleId tourScheduleId,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Checks whether a user is already registered in a specific tour schedule.
    /// </summary>
    Task<bool> ExistsByTourScheduleIdAndUserIdAsync(
        TourScheduleId tourScheduleId,
        UserId userId,
        CancellationToken cancellationToken = default);
}
