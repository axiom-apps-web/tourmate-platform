using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.Commands;
using Tourmate.Platform.Shared.Application.Model;

namespace Tourmate.Platform.Iam.Application.CommandServices;

public interface ITourGuideCommandService
{
    Task<Result<TourGuide>> Handle(CreateTourGuideCommand command, CancellationToken cancellationToken);
    Task<TourGuide?> Handle(UpdateTourGuideCommand command, CancellationToken cancellationToken);
    Task<bool> Handle(DeleteTourGuideCommand command, CancellationToken cancellationToken);
}
