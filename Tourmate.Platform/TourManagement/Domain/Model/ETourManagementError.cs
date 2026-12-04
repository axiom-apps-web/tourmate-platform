namespace Tourmate.Platform.TourManagement.Domain.Model;

public enum ETourManagementError
{
    TourNotFound,
    InvalidTourData,
    TourPublicationFailed,
    MakeUnavailableTourFailed,
    AddCheckpointFailed,
    RemoveCheckpointFailed,
    TourScheduleNotFound,
    OpenTourScheduleFailed,
    InvalidTourScheduleData,
    CloseTourScheduleFailed,
    AddParticipantFailed,
    RemoveParticipantFailed,
    ParticipantNotFound,
    UserNotFound,
    ParticipantAlreadyExists,
    InvalidParticipantData,
    DatabaseError,
    InternalServerError
}