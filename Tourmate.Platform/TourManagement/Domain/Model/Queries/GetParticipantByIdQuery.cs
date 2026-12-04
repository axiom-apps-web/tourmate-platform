using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Queries;

public record GetParticipantByIdQuery(ParticipantId ParticipantId)
{
    public GetParticipantByIdQuery(int participantId)
        : this(new ParticipantId(participantId))
    {
    }
}
