using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class ParticipantResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts a <see cref="Participant" /> entity to its <see cref="ParticipantResource" /> representation.
    /// </summary>
    /// <param name="entity">
    ///     The <see cref="Participant" /> entity to convert. Must not be null.
    /// </param>
    /// <returns>
    ///     A <see cref="ParticipantResource" /> object representing the provided participant.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="entity" /> is null.</exception>
    public static ParticipantResource ToResourceFromEntity(Participant entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Participant entity cannot be null when converting to resource.");

        return new ParticipantResource(
            entity.Id.Value,
            entity.TourScheduleId.Value,
            entity.UserId.Value,
            entity.JoinedAt.UtcDateTime);
    }
}
