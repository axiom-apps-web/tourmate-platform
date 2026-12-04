namespace Tourmate.Platform.Iam.Domain.Model.Commands;

public record UpdateTourGuideCommand(
    int Id,
    int AgencyId,
    IReadOnlyList<string> Languages,
    string PhoneNumber);
