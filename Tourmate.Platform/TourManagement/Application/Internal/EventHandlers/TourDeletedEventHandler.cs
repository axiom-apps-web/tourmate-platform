using Tourmate.Platform.Shared.Application.Internal.EventHandlers;
using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourManagement.Domain.Model.Events;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Application.Internal.EventHandlers;

public class TourDeletedEventHandler(ILogger<TourDeletedEventHandler> logger, ITourScheduleRepository tourScheduleRepository, IUnitOfWork unitOfWork) : IEventHandler<TourDeletedEvent>
{
    public async Task Handle(TourDeletedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting schedules for Tour ID {TourId}", domainEvent.TourId.Value);
        await tourScheduleRepository.DeleteAllByTourIdAsync(domainEvent.TourId, cancellationToken);
        await unitOfWork.CompleteAsync();

        
    }
}