using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Queries;

namespace Tourmate.Platform.TourManagement.Application.QueryService;

public interface IParticipantQueryService
{
    /// <summary>
    ///     Handles retrieving a participant by its identifier.
    /// </summary>
    Task<Participant?> Handle(GetParticipantByIdQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles retrieving all participants.
    /// </summary>
    Task<IEnumerable<Participant>> Handle(GetAllParticipantsQuery query, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles retrieving all participants registered in a specific tour schedule.
    /// </summary>
    Task<IEnumerable<Participant>> Handle(GetAllParticipantsByTourScheduleIdQuery query, CancellationToken cancellationToken);
}
