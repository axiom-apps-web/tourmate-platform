using Tourmate.Platform.Iam.Application.CommandServices;
using Tourmate.Platform.Iam.Domain.Model;
using Tourmate.Platform.Iam.Domain.Model.Aggregates;
using Tourmate.Platform.Iam.Domain.Model.Commands;
using Tourmate.Platform.Iam.Domain.Model.ValueObjects;
using Tourmate.Platform.Iam.Domain.Repositories;
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.Iam.Application.Internal.CommandServices;

public class TourGuideCommandService(
    ITourGuideRepository tourGuideRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ITourGuideCommandService
{
    public async Task<Result<TourGuide>> Handle(
        CreateTourGuideCommand command,
        CancellationToken cancellationToken)
    {
        var userId = new UserId(command.UserId);
        var user = await userRepository.FindByIdAsNoTrackingAsync(userId, cancellationToken);
        if (user is null)
            return Result<TourGuide>.Failure(TourGuideError.UserNotFound, "The specified user was not found.");
        if (user.Role != ERoles.Guide)
            return Result<TourGuide>.Failure(TourGuideError.UserIsNotGuide, "The specified user is not a tour guide.");
        if (await tourGuideRepository.FindByUserIdAsync(userId, cancellationToken) is not null)
            return Result<TourGuide>.Failure(
                TourGuideError.UserAlreadyHasTourGuide,
                "The specified user already has a tour guide profile.");

        var tourGuide = new TourGuide(userId, command.AgencyId, command.Languages, command.PhoneNumber);
        await tourGuideRepository.AddAsync(tourGuide, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<TourGuide>.Success(tourGuide);
    }

    public async Task<TourGuide?> Handle(
        UpdateTourGuideCommand command,
        CancellationToken cancellationToken)
    {
        var tourGuide = await tourGuideRepository.FindByIdAsync(command.Id, cancellationToken);
        if (tourGuide is null) return null;

        tourGuide.UpdateDetails(command.AgencyId, command.Languages, command.PhoneNumber);
        await unitOfWork.CompleteAsync(cancellationToken);
        return tourGuide;
    }

    public async Task<bool> Handle(DeleteTourGuideCommand command, CancellationToken cancellationToken)
    {
        var tourGuide = await tourGuideRepository.FindByIdAsync(command.Id, cancellationToken);
        if (tourGuide is null) return false;

        tourGuideRepository.Remove(tourGuide);
        await unitOfWork.CompleteAsync(cancellationToken);
        return true;
    }
}
