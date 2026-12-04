using Tourmate.Platform.Iam.Domain.Model.Commands;
using Tourmate.Platform.Iam.Interfaces.Rest.Resources;

namespace Tourmate.Platform.Iam.Interfaces.Rest.Transform;

public static class TourGuideCommandFromResourceAssembler
{
    public static CreateTourGuideCommand ToCreateCommand(CreateTourGuideResource resource) =>
        new(resource.UserId, resource.AgencyId, resource.Languages, resource.PhoneNumber);

    public static UpdateTourGuideCommand ToUpdateCommand(int id, UpdateTourGuideResource resource) =>
        new(id, resource.AgencyId, resource.Languages, resource.PhoneNumber);
}
