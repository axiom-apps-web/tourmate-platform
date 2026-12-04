namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

public record TourResource(
    int Id,
    int AgencyId,
    string Title,
    string Description,
    string Duration,
    string DifficultyLevel,
    string Status,
    double Amount,
    string Currency,
    List<CheckpointResource> Checkpoints
    );