using Tourmate.Platform.Iam.Application.QueryServices;
using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.Queries;
using Tourmate.Platform.Iam.Domain.Repositories;

namespace Tourmate.Platform.Iam.Application.Internal.QueryServices;

public class TourGuideQueryService(ITourGuideRepository tourGuideRepository) : ITourGuideQueryService
{
    public Task<TourGuide?> Handle(GetTourGuideByIdQuery query, CancellationToken cancellationToken) =>
        tourGuideRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);

    public Task<IEnumerable<TourGuide>> Handle(
        GetAllTourGuidesQuery query,
        CancellationToken cancellationToken) =>
        tourGuideRepository.ListAsNoTrackingAsync(cancellationToken);
}
