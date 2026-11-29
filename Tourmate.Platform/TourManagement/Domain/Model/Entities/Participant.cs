using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Entities;

public class Participant
{
    public ParticipantId Id { get; }
    public TourScheduleId TourScheduleId { get; private set; }
    public UserId UserId { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    private Participant()
    {
    }

    public Participant(UserId userId)
    {
        UserId = userId;
        JoinedAt = DateTimeOffset.UtcNow;
    }

    public Participant(TourScheduleId tourScheduleId, UserId userId)
    {
        TourScheduleId = tourScheduleId;
        UserId = userId;
        JoinedAt = DateTimeOffset.UtcNow;
    }

    public Participant(CreateParticipantCommand command)
        : this(command.TourScheduleId, command.UserId)
    {
    }
}