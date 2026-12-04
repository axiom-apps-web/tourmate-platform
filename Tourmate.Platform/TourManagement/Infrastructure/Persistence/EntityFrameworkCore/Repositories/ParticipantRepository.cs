using Microsoft.EntityFrameworkCore;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Tourmate.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Represents the participant repository in the Tour Management context.
/// </summary>
/// <param name="context">
///     The <see cref="AppDbContext" /> to use.
/// </param>
public class ParticipantRepository(AppDbContext context)
    : BaseRepository<Participant>(context), IParticipantRepository
{
    /// <inheritdoc />
    public override async Task<Participant?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var participantId = new ParticipantId(id);
        return await Context.Set<Participant>()
            .FirstOrDefaultAsync(participant => participant.Id == participantId, cancellationToken);
    }

    /// <inheritdoc />
    public override async Task<Participant?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
    {
        var participantId = new ParticipantId(id);
        return await Context.Set<Participant>()
            .AsNoTracking()
            .FirstOrDefaultAsync(participant => participant.Id == participantId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Participant>> FindAllByTourScheduleIdAsNoTrackingAsync(
        TourScheduleId tourScheduleId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Participant>()
            .AsNoTracking()
            .Where(participant => participant.TourScheduleId == tourScheduleId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByTourScheduleIdAndUserIdAsync(
        TourScheduleId tourScheduleId,
        UserId userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Participant>()
            .AnyAsync(participant => participant.TourScheduleId == tourScheduleId && participant.UserId == userId,
                cancellationToken);
    }
}
