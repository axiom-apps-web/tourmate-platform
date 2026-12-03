using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class AddCheckpointCommandFromResourceAssembler
{
    public static AddCheckpointCommand toCommandFromResource(int tourId,AddCheckpointResource resource)
    {
        return new AddCheckpointCommand(
            tourId,
            resource.Name,
            resource.Xaxis,
            resource.Yaxis,
            resource.Order,
            resource.Description);
    }
}