using Tourmate.Platform.TourManagement.Application.QueryService;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Queries;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Application.Internal.QueryServices;

/// <summary>
///     Participant query service
/// </summary>
public class ParticipantQueryService(IParticipantRepository participantRepository)
    : IParticipantQueryService
{
    /// <inheritdoc />
    public async Task<Participant?> Handle(GetParticipantByIdQuery query, CancellationToken cancellationToken)
    {
        return await participantRepository.FindByIdAsNoTrackingAsync(query.ParticipantId.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Participant>> Handle(GetAllParticipantsQuery query, CancellationToken cancellationToken)
    {
        return await participantRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Participant>> Handle(
        GetAllParticipantsByTourScheduleIdQuery query,
        CancellationToken cancellationToken)
    {
        return await participantRepository.FindAllByTourScheduleIdAsNoTrackingAsync(query.TourScheduleId, cancellationToken);
    }
}
