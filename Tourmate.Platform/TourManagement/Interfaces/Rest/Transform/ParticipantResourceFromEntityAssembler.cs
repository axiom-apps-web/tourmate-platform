using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class ParticipantResourceFromEntityAssembler
{
    public static ParticipantResource ToResourceFromEntity(Participant entity)
    {
        return new ParticipantResource(
            entity.Id,
            entity.UserId,
            entity.JoinedAt);
    }
}