using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class UpdateTourScheduleCommandFromResourceAssembler
{
    public static UpdateTourScheduleCommand ToCommandFromResource(int tourScheduleId, UpdateTourScheduleResource resource)
    {
        return new UpdateTourScheduleCommand(tourScheduleId, resource.DepartureDateTime, resource.MaxCapacity);
    }
}