using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Queries;

public record GetAllParticipantsByTourScheduleIdQuery(TourScheduleId TourScheduleId)
{
    public GetAllParticipantsByTourScheduleIdQuery(int tourScheduleId)
        : this(new TourScheduleId(tourScheduleId))
    {
    }
}
