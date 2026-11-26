using Tourmate.Platform.Profiles.Application.CommandServices;
using Tourmate.Platform.Profiles.Application.QueryServices;
using Tourmate.Platform.Profiles.Domain.Model.Commands;
using Tourmate.Platform.Profiles.Domain.Model.Queries;
using Tourmate.Platform.Profiles.Domain.Model.ValueObjects;
using Tourmate.Platform.Profiles.Interfaces.Acl;

namespace Tourmate.Platform.Profiles.Application.Acl;

/// <summary>
///     Facade for the profiles context
/// </summary>
/// <param name="profileCommandService">
///     The profile command service
/// </param>
/// <param name="profileQueryService">
///     The profile query service
/// </param>
public class ProfilesContextFacade(
    IProfileCommandService profileCommandService,
    IProfileQueryService profileQueryService
) : IProfilesContextFacade
{
    // inheritedDoc
    public async Task<int> CreateProfile(UserId userId, string firstName, string lastName, string email, string street, string number,
        string city,
        string postalCode, string country, CancellationToken cancellationToken)
    {
        var createProfileCommand =
            new CreateProfileCommand(userId, firstName, lastName, email, street, number, city, postalCode, country);
        var result = await profileCommandService.Handle(createProfileCommand, cancellationToken);
        return result.Value?.Id.Value ?? 0;
    }

    // inheritedDoc
    public async Task<int> FetchProfileIdByEmail(string email, CancellationToken cancellationToken)
    {
        var getProfileByEmailQuery = new GetProfileByEmailQuery(new EmailAddress(email));
        var profile = await profileQueryService.Handle(getProfileByEmailQuery, cancellationToken);
        return profile?.Id.Value ?? 0;
    }
}