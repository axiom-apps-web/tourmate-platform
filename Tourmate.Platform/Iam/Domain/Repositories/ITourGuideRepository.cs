using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.Iam.Domain.Repositories;

public interface ITourGuideRepository : IBaseRepository<TourGuide>
{
    Task<TourGuide?> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken);
}
