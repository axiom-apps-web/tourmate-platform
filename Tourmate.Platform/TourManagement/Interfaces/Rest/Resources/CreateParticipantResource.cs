namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

public record CreateParticipantResource(
    int TourScheduleId,
    int UserId
);
