using Tourmate.Platform.Shared.Domain.Model;
using Tourmate.Platform.Shared.Domain.Model.ValueObjects;

namespace Tourmate.Platform.Profiles.Domain.Model.ValueObjects;

/// <summary>
///     Represents the strongly-typed identifier for a profile in the Profiles bounded context.
/// </summary>
/// <param name="Value">The underlying identifier value.</param>
public readonly record struct ProfileId(int Value) : IEntityId<int>
{
    public static implicit operator int(ProfileId id) => id.Value;
    public static implicit operator ProfileId(int value) => new(value);

    public override string ToString() => Value.ToString();
}
