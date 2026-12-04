using Tourmate.Platform.TourManagement.Domain.Model.ValueObjects;

namespace Tourmate.Platform.TourManagement.Domain.Model.Commands;

public record DeleteTourScheduleCommand(TourScheduleId TourScheduleId);