using Tourmate.Platform.Iam.Domain.Model.ValueObjects;

namespace Tourmate.Platform.Iam.Interfaces.Rest.Resources;

public record SignUpResource(string Username, string Password, ERoles Role);