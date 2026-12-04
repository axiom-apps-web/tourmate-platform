using Tourmate.Platform.Profiles.Application.CommandServices;
using Tourmate.Platform.Profiles.Domain.Model;
using Tourmate.Platform.Profiles.Domain.Model.Aggregates;
using Tourmate.Platform.Profiles.Domain.Model.Commands;
using Tourmate.Platform.Profiles.Domain.Repositories;
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.Profiles.Application.Internal.CommandServices;

/// <summary>
///     Profile command service
/// </summary>
/// <param name="profileRepository">
///     Profile repository
/// </param>
/// <param name="unitOfWork">
///     Unit of work
/// </param>
public class ProfileCommandService(
    IProfileRepository profileRepository,
    IUnitOfWork unitOfWork)
    : IProfileCommandService
{
    /// <inheritdoc />
    public async Task<Result<Profile>> Handle(CreateProfileCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId is null || command.UserId.Id <= 0)
            return Result<Profile>.Failure(
                ProfilesError.InvalidProfileData,
                "A valid user ID greater than zero is required to create a profile.");

        var profile = new Profile(command);
        await profileRepository.AddAsync(profile, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Profile>.Success(profile);
    }
}
