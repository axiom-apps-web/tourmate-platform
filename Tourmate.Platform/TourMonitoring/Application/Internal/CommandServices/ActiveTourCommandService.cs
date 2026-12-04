using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourMonitoring.Application.CommandServices;
using Tourmate.Platform.TourMonitoring.Domain.Model.Aggregates;
using Tourmate.Platform.TourMonitoring.Domain.Model.Commands;
using Tourmate.Platform.TourMonitoring.Domain.Model;
using Tourmate.Platform.TourMonitoring.Domain.Repositories;

namespace Tourmate.Platform.TourMonitoring.Application.Internal.CommandServices;

public class ActiveTourCommandService(
    IActiveTourRepository activeTourRepository,
    IUnitOfWork unitOfWork)
    : IActiveTourCommandService
{
    

    /// <inheritdoc />
    public async Task<Result<ActiveTour>> Handle(CreateActiveTourCommand command, CancellationToken cancellationToken)
    {
        var startedAt = DateTimeOffset.UtcNow;
        var guideAlreadyHasTourToday = await activeTourRepository.ExistsByGuideIdAndStartedAtOnUtcDayAsync(
            command.GuideId,
            startedAt,
            cancellationToken);

        if (guideAlreadyHasTourToday)
            return Result<ActiveTour>.Failure(
                TourMonitoringError.GuideAlreadyHasActiveTourToday,
                "No se puede crear el tour activo: el guía ya tiene otro tour iniciado el mismo día.");

        var activeTour = new ActiveTour(command, startedAt);
        await activeTourRepository.AddAsync(activeTour, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<ActiveTour>.Success(activeTour);
    }

    /// <inheritdoc />
    public async Task<Result<ActiveTour>> Handle(UpdateActiveTourCommand command, CancellationToken cancellationToken)
    {
        var activeTour = await activeTourRepository.FindByIdAsync(command.ActiveTourId, cancellationToken);
        if (activeTour is null)
            return Result<ActiveTour>.Failure(
                TourMonitoringError.ActiveTourNotFound,
                "The specified active tour was not found.");

        activeTour.Update(command.TourScheduleId, command.GuideId, command.CurrentLatitude, command.CurrentLongitude);
        activeTourRepository.Update(activeTour);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<ActiveTour>.Success(activeTour);
    }

    /// <inheritdoc />
    public async Task<Result> Handle(DeleteActiveTourCommand command, CancellationToken cancellationToken)
    {
        var activeTour = await activeTourRepository.FindByIdAsync(command.ActiveTourId, cancellationToken);
        if (activeTour is null)
            return Result.Failure(
                TourMonitoringError.ActiveTourNotFound,
                "The specified active tour was not found.");

        activeTourRepository.Remove(activeTour);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result.Success();
    }
}