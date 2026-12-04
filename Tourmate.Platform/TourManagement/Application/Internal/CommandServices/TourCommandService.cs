using Cortex.Mediator;
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourManagement.Application.CommandServices;
using Tourmate.Platform.TourManagement.Domain.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Errors;
using Tourmate.Platform.TourManagement.Domain.Model.Events;
using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Application.Internal.CommandServices;

public class TourCommandService(
    ITourRepository tourRepository,
    IUnitOfWork unitOfWork,
    IMediator mediator):  ITourCommandService
{
    public async Task<Result<Tour>> Handle(CreateTourCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var tour = new Tour(command);
            await tourRepository.AddAsync(tour, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            await mediator.PublishAsync(new TourCreatedEvent(tour.Id, tour.AgencyId, tour.Details.Title));
            
            return Result<Tour>.Success(tour);
            
        }
        catch (ArgumentException)
        {
            return Result<Tour>.Failure(TourManagementErrors.InvalidTourData, ETourManagementError.InvalidTourData);
        }
    }

    public async Task<Result<Tour>> Handle(UpdateTourCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.TourId, cancellationToken);
        if (tour is null)
            return Result<Tour>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        try
        {
            var details = new TourDetails(command.Title, command.Description, command.Duration,
                command.DifficultyLevel);
            var price = new Money(command.Amount, command.Currency);

            tour.ChangeDetails(details, price);
        }
        catch (ArgumentException)
        {
            return Result<Tour>.Failure(TourManagementErrors.InvalidTourData, ETourManagementError.InvalidTourData);
        }
        
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Tour>.Success(tour);
    }

    public async Task<Result> Handle(DeleteTourCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.Id, cancellationToken);
        if (tour is null)
            return Result.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        tourRepository.Remove(tour);
        await unitOfWork.CompleteAsync(cancellationToken);

        await mediator.PublishAsync(new TourDeletedEvent(tour.Id));
        return Result.Success();
    }

    public async Task<Result<Tour>> Handle(PublishTourCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.TourId, cancellationToken);
        if (tour is null)
            return Result<Tour>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        try
        {
            tour.Publish();
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Tour>.Success(tour);
        }
        catch (InvalidOperationException e)
        {
            return Result<Tour>.Failure(ETourManagementError.TourPublicationFailed, e.Message);
        }
    }

    public async Task<Result<Tour>> Handle(MakeUnavailableTourCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.TourId, cancellationToken);
        if (tour is null)
            return Result<Tour>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        try
        {
            tour.MakeUnavailable();
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Tour>.Success(tour);
        }
        catch (InvalidOperationException e)
        {
            return Result<Tour>.Failure(ETourManagementError.MakeUnavailableTourFailed, e.Message);
        }
    }

    public async Task<Result<Tour>> Handle(AddCheckpointCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.TourId, cancellationToken);
        if (tour is null)
            return Result<Tour>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        try
        {
            var checkpoint = new Checkpoint(command.Name, command.Xaxis, command.Yaxis, command.Order,
                command.Description);

            tour.AddCheckpoint(checkpoint);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Tour>.Success(tour);
        }
        catch (InvalidOperationException e)
        {
            return Result<Tour>.Failure(ETourManagementError.AddCheckpointFailed, e.Message);
        }
    }

    public async Task<Result<Tour>> Handle(RemoveCheckpointCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsync(command.TourId, cancellationToken);
        if (tour is null)
            return Result<Tour>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);

        try
        {
            tour.RemoveCheckpoint(command.CheckpointId);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Tour>.Success(tour);
        }
        catch (InvalidOperationException e)
        {
            return Result<Tour>.Failure(ETourManagementError.RemoveCheckpointFailed, e.Message);
        }
    }
}