namespace Tourmate.Platform.Iam.Interfaces.Rest.Resources;

public record TourGuideResource(
    int Id,
    int UserId,
    int AgencyId,
    IReadOnlyList<string> Languages,
    string PhoneNumber);
