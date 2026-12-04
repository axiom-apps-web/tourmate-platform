using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class TourScheduleResourceFromEntityAssembler
{
    public static TourScheduleResource ToResourceFromEntity(TourSchedule entity)
    {
        
        var participants = entity.Participants.Select(ParticipantResourceFromEntityAssembler.ToResourceFromEntity).ToList();

        return new TourScheduleResource(
            entity.Id,
            entity.TourId,
            entity.Status.ToString(),
            entity.DepartureDateTime.Value,
            entity.MaxCapacity,
            participants);
    }
}