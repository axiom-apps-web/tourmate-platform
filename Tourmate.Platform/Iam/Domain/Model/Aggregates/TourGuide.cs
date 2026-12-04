using System.Text.Json;
using Tourmate.Platform.Iam.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Domain.Model.Aggregates.Internal;

namespace Tourmate.Platform.Iam.Domain.Model.Aggregates;

public class TourGuide : AggregateRoot
{
    private TourGuide() { }

    public TourGuide(UserId userId, int agencyId, IEnumerable<string> languages, string phoneNumber)
    {
        if (userId.Value <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        UserId = userId;
        UpdateDetails(agencyId, languages, phoneNumber);
    }

    public int Id { get; private set; }
    public UserId UserId { get; private set; }
    public int AgencyId { get; private set; }
    public List<string> Languages { get; private set; } = [];
    public string PhoneNumber { get; private set; } = string.Empty;

    public void UpdateDetails(int agencyId, IEnumerable<string> languages, string phoneNumber)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(agencyId);
        ArgumentNullException.ThrowIfNull(languages);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        var languageList = languages.Select(language => language.Trim()).ToList();
        if (languageList.Count == 0 || languageList.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("At least one valid language is required.", nameof(languages));

        AgencyId = agencyId;
        Languages = languageList;
        PhoneNumber = phoneNumber.Trim();
    }

    public static string SerializeLanguages(List<string> languages) =>
        JsonSerializer.Serialize(languages);

    public static List<string> DeserializeLanguages(string languages) =>
        JsonSerializer.Deserialize<List<string>>(languages) ?? [];
}
