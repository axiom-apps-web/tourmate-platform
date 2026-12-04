namespace Tourmate.Platform.Iam.Domain.Model.Commands;

public record CreateTourGuideCommand(
    int UserId,
    int AgencyId,
    IReadOnlyList<string> Languages,
    string PhoneNumber);
