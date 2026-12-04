using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;

namespace Tourmate.Platform.TourManagement.Application.CommandService;

public interface IParticipantCommandService
{
    /// <summary>
    ///     Handles the creation of a participant in a tour schedule.
    /// </summary>
    Task<Result<Participant>> Handle(CreateParticipantCommand command, CancellationToken cancellationToken);

    /// <summary>
    ///     Handles deleting a participant by its identifier.
    /// </summary>
    Task<Result> Handle(DeleteParticipantCommand command, CancellationToken cancellationToken);
}
