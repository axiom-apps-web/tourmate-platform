using System.ComponentModel.DataAnnotations;

namespace Tourmate.Platform.Iam.Interfaces.Rest.Resources;

public record CreateTourGuideResource(
    [property: Range(1, int.MaxValue)] int UserId,
    [property: Range(1, int.MaxValue)] int AgencyId,
    [property: Required, MinLength(1)] IReadOnlyList<string> Languages,
    [property: Required, Phone, StringLength(32)] string PhoneNumber);
