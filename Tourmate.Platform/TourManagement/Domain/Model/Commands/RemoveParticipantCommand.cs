using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record RemoveParticipantCommand(TourScheduleId TourScheduleId, ParticipantId ParticipantId);