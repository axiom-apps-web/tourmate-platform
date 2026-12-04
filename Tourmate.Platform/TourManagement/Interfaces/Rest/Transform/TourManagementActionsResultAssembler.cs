using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Tourmate.Platform.Resources.Errors;
using Tourmate.Platform.Shared.Application.Model;
using Tourmate.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Tourmate.Platform.TourManagement.Domain.Model;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.Entities;


namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

public static class TourManagementActionsResultAssembler
{
    private static int ToStatusCodeFromTourManagementError(ETourManagementError error)
    {
        return error switch
        {
            ETourManagementError.TourNotFound => StatusCodes.Status404NotFound,
            ETourManagementError.InvalidTourData => StatusCodes.Status422UnprocessableEntity,
            ETourManagementError.TourScheduleNotFound => StatusCodes.Status404NotFound,
            ETourManagementError.ParticipantNotFound => StatusCodes.Status404NotFound,
            ETourManagementError.UserNotFound => StatusCodes.Status404NotFound,
            ETourManagementError.ParticipantAlreadyExists => StatusCodes.Status409Conflict,
            ETourManagementError.InvalidParticipantData => StatusCodes.Status400BadRequest,
            ETourManagementError.DatabaseError => StatusCodes.Status500InternalServerError,
            ETourManagementError.InternalServerError => StatusCodes.Status500InternalServerError,
            ETourManagementError.TourPublicationFailed => StatusCodes.Status409Conflict,
            ETourManagementError.MakeUnavailableTourFailed => StatusCodes.Status409Conflict,
            ETourManagementError.AddCheckpointFailed => StatusCodes.Status409Conflict,
            ETourManagementError.RemoveCheckpointFailed => StatusCodes.Status404NotFound,
            ETourManagementError.OpenTourScheduleFailed => StatusCodes.Status409Conflict,
            ETourManagementError.InvalidTourScheduleData => StatusCodes.Status422UnprocessableEntity,
            ETourManagementError.CloseTourScheduleFailed => StatusCodes.Status409Conflict,
            ETourManagementError.AddParticipantFailed => StatusCodes.Status409Conflict,
            ETourManagementError.RemoveParticipantFailed => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
    }

    public static IActionResult ToActionResultFromResult<T>(
        ControllerBase controller,
        Result<T> result,
        ProblemDetailsFactory problemDetailsFactory,
        Func<T, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromCreateTourResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromGetTourByIdResult(
        ControllerBase controller,
        Tour? tour,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (tour is null)
        {
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromTourManagementError(ETourManagementError.TourNotFound),
                ETourManagementError.TourNotFound,
                errorLocalizer[nameof(ETourManagementError.TourNotFound)]);
        }
        return successAction(tour);
    }
    
    public static IActionResult ToActionResultFromGetTourScheduleByIdResult(
        ControllerBase controller,
        TourSchedule? tourSchedule,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<TourSchedule, IActionResult> successAction)
    {
        if (tourSchedule is null)
        {
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromTourManagementError(ETourManagementError.TourScheduleNotFound),
                ETourManagementError.TourScheduleNotFound,
                errorLocalizer[nameof(ETourManagementError.TourScheduleNotFound)]);
        }
        return successAction(tourSchedule);
    }
    
    public static IActionResult ToActionResultFromUpdateTourResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
    
    public static IActionResult ToActionResultFromDeleteTourResult(
        ControllerBase controller,
        Result result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory)
    {
        if (result.IsSuccess) return controller.NoContent();

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromCreateParticipantResult(
        ControllerBase controller,
        Result<Participant> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Participant, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromGetParticipantByIdResult(
        ControllerBase controller,
        Participant? participant,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Participant, IActionResult> successAction)
    {
        if (participant is null)
        {
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromTourManagementError(ETourManagementError.ParticipantNotFound),
                ETourManagementError.ParticipantNotFound,
                errorLocalizer[nameof(ETourManagementError.ParticipantNotFound)]);
        }
        return successAction(participant);
    }

    public static IActionResult ToActionResultFromDeleteParticipantResult(
        ControllerBase controller,
        Result result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory)
    {
        if (result.IsSuccess) return controller.NoContent();

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
    
    public static IActionResult ToActionResultFromDeleteTourScheduleResult(
        ControllerBase controller,
        Result result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory)
    {
        if (result.IsSuccess) return controller.NoContent();

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromPublishTourResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromMakeUnavailableTourResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromAddCheckpointResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        
        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
    
    public static IActionResult ToActionResultFromRemoveCheckpointResult(
        ControllerBase controller,
        Result<Tour> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Tour, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        
        var statusCode = ToStatusCodeFromTourManagementError((ETourManagementError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}