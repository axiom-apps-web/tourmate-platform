using Tourmate.Platform.Iam.Domain.Model.ValueObjects;

namespace Tourmate.Platform.Iam.Interfaces.Rest.Resources;

public record UserResource(int Id, string Username, ERoles Role);