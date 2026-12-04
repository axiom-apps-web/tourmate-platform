using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class CreateTourScheduleCommandFromResourceAssembler
{
    public static CreateTourScheduleCommand ToCommandFromResource(CreateTourScheduleResource resource)
    {
        return new CreateTourScheduleCommand(
            resource.TourId,
            resource.DepartureDateTime,
            resource.MaxCapacity);
    }
}