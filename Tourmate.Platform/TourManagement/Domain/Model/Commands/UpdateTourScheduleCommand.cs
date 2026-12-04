using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record UpdateTourScheduleCommand(
    TourScheduleId TourScheduleId,
    DateTimeOffset DepartureDateTime,
    int MaxCapacity
    );