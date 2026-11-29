using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record DeleteParticipantCommand(ParticipantId ParticipantId)
{
    public DeleteParticipantCommand(int participantId)
        : this(new ParticipantId(participantId))
    {
    }
}
