
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Application.CommandServices;

public interface ITourCommandService
{
    Task<Result<Tour>> Handle(CreateTourCommand command, CancellationToken cancellationToken);
    
    Task<Result<Tour>> Handle(UpdateTourCommand command, CancellationToken cancellationToken);
    
    Task<Result> Handle(DeleteTourCommand command, CancellationToken cancellationToken);
    
    Task<Result<Tour>> Handle(PublishTourCommand command, CancellationToken cancellationToken);
    
    Task<Result<Tour>> Handle(MakeUnavailableTourCommand command, CancellationToken cancellationToken);
    
    Task<Result<Tour>> Handle(AddCheckpointCommand command, CancellationToken cancellationToken);
    
    Task<Result<Tour>> Handle(RemoveCheckpointCommand command, CancellationToken cancellationToken);
    
}