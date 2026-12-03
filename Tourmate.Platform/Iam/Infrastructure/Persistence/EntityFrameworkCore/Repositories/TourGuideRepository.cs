using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.ValueObjects;
using Tourmate.Platform.Iam.Domain.Repositories;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tourmate.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class TourGuideRepository(AppDbContext context)
    : BaseRepository<TourGuide>(context), ITourGuideRepository
{
    public Task<TourGuide?> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken) =>
        Context.Set<TourGuide>().FirstOrDefaultAsync(guide => guide.UserId == userId, cancellationToken);

    public override async Task<IEnumerable<TourGuide>> ListAsNoTrackingAsync(
        CancellationToken cancellationToken = default) =>
        await Context.Set<TourGuide>().AsNoTracking().ToListAsync(cancellationToken);
}
