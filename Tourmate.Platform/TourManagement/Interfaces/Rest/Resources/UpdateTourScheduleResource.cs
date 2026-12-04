namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

public record UpdateTourScheduleResource(DateTimeOffset DepartureDateTime, int MaxCapacity);