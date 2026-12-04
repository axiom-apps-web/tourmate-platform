using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;

namespace Tourmate.Platform.TourManagement.Application.CommandServices;

public interface ITourScheduleCommandService
{
    Task<Result<TourSchedule>> Handle(CreateTourScheduleCommand command, CancellationToken cancellationToken);
    
    Task<Result<TourSchedule>> Handle(OpenTourScheduleCommand command, CancellationToken cancellationToken);
    
    Task<Result> Handle(DeleteTourScheduleCommand command, CancellationToken cancellationToken);

    Task<Result<TourSchedule>> Handle(UpdateTourScheduleCommand command, CancellationToken cancellationToken);
    
    Task<Result<TourSchedule>> Handle(CloseTourScheduleCommand command, CancellationToken cancellationToken);
    
    Task<Result<TourSchedule>> Handle(AddParticipantCommand command, CancellationToken cancellationToken);
    
    Task<Result<TourSchedule>> Handle(RemoveParticipantCommand command, CancellationToken cancellationToken);
}