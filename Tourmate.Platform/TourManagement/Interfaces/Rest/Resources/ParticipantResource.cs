namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

public record ParticipantResource(
    int Id,
    int TourScheduleId,
    int UserId,
    DateTimeOffset JoinedAt
    );