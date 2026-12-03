namespace Tourmate.Platform.TourManagement.Domain.Model;

public enum ETourManagementError
{
    TourNotFound,
    InvalidTourData,
    TourPublicationFailed,
    MakeUnavailableTourFailed,
    TourScheduleNotFound,
    DatabaseError,
    InternalServerError
}