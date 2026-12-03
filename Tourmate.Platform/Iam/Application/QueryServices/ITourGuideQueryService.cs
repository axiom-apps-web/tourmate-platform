using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.Queries;

namespace Tourmate.Platform.Iam.Application.QueryServices;

public interface ITourGuideQueryService
{
    Task<TourGuide?> Handle(GetTourGuideByIdQuery query, CancellationToken cancellationToken);
    Task<IEnumerable<TourGuide>> Handle(GetAllTourGuidesQuery query, CancellationToken cancellationToken);
}
