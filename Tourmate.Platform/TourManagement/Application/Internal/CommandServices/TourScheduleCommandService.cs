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

public class TourScheduleCommandService(
    ITourScheduleRepository tourScheduleRepository,
    ITourRepository tourRepository,
    IUnitOfWork unitOfWork,
    IMediator mediator) : ITourScheduleCommandService
{
    public async Task<Result<TourSchedule>> Handle(CreateTourScheduleCommand command, CancellationToken cancellationToken)
    {
        var tour = await tourRepository.FindByIdAsNoTrackingAsync(command.TourId, cancellationToken);
        if(tour is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourNotFound, ETourManagementError.TourNotFound);
        
        var tourSchedule = new TourSchedule(command);
        await tourScheduleRepository.AddAsync(tourSchedule);
        await unitOfWork.CompleteAsync(cancellationToken);

        await mediator.PublishAsync(new TourScheduleCreatedEvent(tourSchedule.Id, tourSchedule.DepartureDateTime,
            tourSchedule.MaxCapacity));
        
        return Result<TourSchedule>.Success(tourSchedule);
    }

    public async Task<Result<TourSchedule>> Handle(OpenTourScheduleCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        try
        {
            tourSchedule.Open();
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<TourSchedule>.Success(tourSchedule);
        }
        catch (InvalidOperationException e)
        {
            return Result<TourSchedule>.Failure(ETourManagementError.OpenTourScheduleFailed, e.Message);
        }
    }

    public async Task<Result> Handle(DeleteTourScheduleCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);
        
        tourScheduleRepository.Remove(tourSchedule);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<TourSchedule>> Handle(UpdateTourScheduleCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        try
        {
            tourSchedule.ChangeDetails(new DepartureDateTime(command.DepartureDateTime), command.MaxCapacity);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<TourSchedule>.Success(tourSchedule);
        }
        catch (ArgumentException e)
        {
            return Result<TourSchedule>.Failure(ETourManagementError.InvalidTourScheduleData, e.Message);
        }
    }

    public async Task<Result<TourSchedule>> Handle(CloseTourScheduleCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        try
        {
            tourSchedule.Close();
            await unitOfWork.CompleteAsync();
            return Result<TourSchedule>.Success(tourSchedule);
        }
        catch (InvalidOperationException e)
        {
            return Result<TourSchedule>.Failure(ETourManagementError.CloseTourScheduleFailed, e.Message);
        }
    }

    public async Task<Result<TourSchedule>> Handle(AddParticipantCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        try
        {
            var participant = new Participant(command.UserId);
            tourSchedule.AddParticipant(participant);
            await unitOfWork.CompleteAsync();
            return Result<TourSchedule>.Success(tourSchedule);
        }
        catch (InvalidOperationException e)
        {
            return Result<TourSchedule>.Failure(ETourManagementError.AddParticipantFailed, e.Message);
        }
    }

    public async Task<Result<TourSchedule>> Handle(RemoveParticipantCommand command, CancellationToken cancellationToken)
    {
        var tourSchedule = await tourScheduleRepository.FindByIdAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<TourSchedule>.Failure(TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        try
        {
            tourSchedule.RemoveParticipant(command.ParticipantId);
            await unitOfWork.CompleteAsync();
            return Result<TourSchedule>.Success(tourSchedule);
        }
        catch (InvalidOperationException e)
        {
            return Result<TourSchedule>.Failure(ETourManagementError.RemoveParticipantFailed, e.Message);
        }
    }
}