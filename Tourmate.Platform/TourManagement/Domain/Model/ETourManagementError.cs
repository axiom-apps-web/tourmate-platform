namespace Tourmate.Platform.TourManagement.Domain.Model;

public enum ETourManagementError
{
    TourNotFound,
    TourScheduleNotFound,
    ParticipantNotFound,
    UserNotFound,
    ParticipantAlreadyExists,
    InvalidParticipantData,
    DatabaseError,
    InternalServerError
}