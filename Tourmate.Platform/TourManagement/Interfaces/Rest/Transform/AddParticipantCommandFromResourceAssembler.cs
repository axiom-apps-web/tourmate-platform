using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class AddParticipantCommandFromResourceAssembler
{
     public static AddParticipantCommand ToCommandFromResource(TourScheduleId tourScheduleId,AddParticipantResource resource)
     {
          return new AddParticipantCommand(tourScheduleId, resource.UserId);
     }
}