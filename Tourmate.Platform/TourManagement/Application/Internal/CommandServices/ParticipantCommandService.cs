using Tourmate.Platform.Iam.Interfaces.Acl;
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Domain.Repositories;
using Tourmate.Platform.TourManagement.Application.CommandService;
using Tourmate.Platform.TourManagement.Domain.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;
using Tourmate.Platform.TourManagement.Domain.Model.Errors;
using Tourmate.Platform.TourManagement.Domain.Repositories;

namespace Tourmate.Platform.TourManagement.Application.Internal.CommandServices;

public class ParticipantCommandService(
    IParticipantRepository participantRepository,
    ITourScheduleRepository tourScheduleRepository,
    IIamContextFacade iamContextFacade,
    IUnitOfWork unitOfWork)
    : IParticipantCommandService
{
    /// <inheritdoc />
    public async Task<Result<Participant>> Handle(CreateParticipantCommand command, CancellationToken cancellationToken)
    {
        if (command.TourScheduleId.Value <= 0 || command.UserId.Value <= 0)
            return Result<Participant>.Failure(
                TourManagementErrors.InvalidParticipantData,
                ETourManagementError.InvalidParticipantData);

        var tourSchedule = await tourScheduleRepository.FindByIdAsNoTrackingAsync(command.TourScheduleId, cancellationToken);
        if (tourSchedule is null)
            return Result<Participant>.Failure(
                TourManagementErrors.TourScheduleNotFound,
                ETourManagementError.TourScheduleNotFound);

        var username = await iamContextFacade.FetchUsernameByUserId(command.UserId.Value, cancellationToken);
        if (string.IsNullOrWhiteSpace(username))
            return Result<Participant>.Failure(
                TourManagementErrors.UserNotFound,
                ETourManagementError.UserNotFound);

        var alreadyRegistered = await participantRepository.ExistsByTourScheduleIdAndUserIdAsync(
            command.TourScheduleId,
            command.UserId,
            cancellationToken);

        if (alreadyRegistered)
            return Result<Participant>.Failure(
                TourManagementErrors.ParticipantAlreadyExists,
                ETourManagementError.ParticipantAlreadyExists);

        var participant = new Participant(command);
        await participantRepository.AddAsync(participant, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Participant>.Success(participant);
    }

    /// <inheritdoc />
    public async Task<Result> Handle(DeleteParticipantCommand command, CancellationToken cancellationToken)
    {
        var participant = await participantRepository.FindByIdAsync(command.ParticipantId.Value, cancellationToken);
        if (participant is null)
            return Result.Failure(
                TourManagementErrors.ParticipantNotFound,
                ETourManagementError.ParticipantNotFound);

        participantRepository.Remove(participant);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result.Success();
    }
}
