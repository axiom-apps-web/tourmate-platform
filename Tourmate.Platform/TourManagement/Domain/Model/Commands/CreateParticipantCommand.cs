using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record CreateParticipantCommand(
    TourScheduleId TourScheduleId,
    UserId UserId)
{
    public CreateParticipantCommand(int tourScheduleId, int userId)
        : this(new TourScheduleId(tourScheduleId), new UserId(userId))
    {
    }
}
