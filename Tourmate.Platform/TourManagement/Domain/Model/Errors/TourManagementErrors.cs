using Tourmate.Platform.Shared.Domain.Model.Errors;

namespace Tourmate.Platform.TourManagement.Domain.Model.Errors;

public static class TourManagementErrors
{
    public static readonly Error TourNotFound =
        Error.NotFound("TourManagement.TourNotFound", "The specified tour was not found");
    
    public static readonly Error TourScheduleNotFound =
        Error.NotFound("TourManagement.TourScheduleNotFound", "The specified tour schedule was not found");

    public static readonly Error InvalidTourData =
        Error.Validation("TourManagement.InvalidTourData", "The tour input data is invalid.");
}