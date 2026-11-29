using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class CreateParticipantCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts a <see cref="CreateParticipantResource" /> to a <see cref="CreateParticipantCommand" />.
    /// </summary>
    /// <param name="resource">
    ///     The <see cref="CreateParticipantResource" /> containing the data for registering a participant. Must not be null.
    /// </param>
    /// <returns>
    ///     A new <see cref="CreateParticipantCommand" /> instance.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="resource" /> is null.</exception>
    public static CreateParticipantCommand ToCommandFromResource(CreateParticipantResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource),
                "CreateParticipantResource cannot be null when converting to command.");

        return new CreateParticipantCommand(
            resource.TourScheduleId,
            resource.UserId);
    }
}
