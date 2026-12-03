using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Interfaces.Rest.Resources;

namespace Tourmate.Platform.Iam.Interfaces.Rest.Transform;

public static class TourGuideResourceFromEntityAssembler
{
    public static TourGuideResource ToResourceFromEntity(TourGuide entity) =>
        new(entity.Id, entity.UserId.Value, entity.AgencyId, entity.Languages, entity.PhoneNumber);
}
