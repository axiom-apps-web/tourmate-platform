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

    public static readonly Error ParticipantNotFound =
        Error.NotFound("TourManagement.ParticipantNotFound", "The specified participant was not found.");

    public static readonly Error UserNotFound =
        Error.NotFound("TourManagement.UserNotFound", "The specified user was not found.");

    public static readonly Error ParticipantAlreadyExists =
        Error.Conflict("TourManagement.ParticipantAlreadyExists", "The user is already registered in the specified tour schedule.");

    public static readonly Error InvalidParticipantData =
        Error.Validation("TourManagement.InvalidParticipantData", "TourScheduleId and UserId must be greater than zero.");
}