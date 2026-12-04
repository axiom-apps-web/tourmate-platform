using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Tourmate.Platform.Resources.Errors;
using Tourmate.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Tourmate.Platform.TourManagement.Application.CommandService;
using Tourmate.Platform.TourManagement.Application.QueryService;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Queries;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Participant endpoints")]
public class ParticipantsController(
    IParticipantQueryService participantQueryService,
    IParticipantCommandService participantCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    [HttpGet("{participantId:int}")]
    [EndpointSummary("Get a participant by its id")]
    [EndpointDescription("Get a participant by its unique identifier")]
    [ProducesResponseType(typeof(ParticipantResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetParticipantById(
        [FromRoute] int participantId,
        CancellationToken cancellationToken)
    {
        var getParticipantByIdQuery = new GetParticipantByIdQuery(participantId);
        var participant = await participantQueryService.Handle(getParticipantByIdQuery, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromGetParticipantByIdResult(
            this,
            participant,
            _errorLocalizer,
            _problemDetailsFactory,
            foundParticipant => Ok(ParticipantResourceFromEntityAssembler.ToResourceFromEntity(foundParticipant)));
    }

    [HttpGet]
    [EndpointSummary("Get all participants")]
    [EndpointDescription("Get all participants. Use the optional tourScheduleId parameter to filter participants by tour schedule")]
    [ProducesResponseType(typeof(IEnumerable<ParticipantResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllParticipants(
        [FromQuery] int? tourScheduleId,
        CancellationToken cancellationToken)
    {
        var participants = tourScheduleId.HasValue
            ? await participantQueryService.Handle(
                new GetAllParticipantsByTourScheduleIdQuery(tourScheduleId.Value),
                cancellationToken)
            : await participantQueryService.Handle(
                new GetAllParticipantsQuery(),
                cancellationToken);

        var participantResources = participants.Select(ParticipantResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(participantResources);
    }

    [HttpPost]
    [EndpointSummary("Register a participant")]
    [EndpointDescription("Register a user as a participant in a tour schedule")]
    [ProducesResponseType(typeof(ParticipantResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateParticipant(
        [FromBody] CreateParticipantResource resource,
        CancellationToken cancellationToken)
    {
        var createParticipantCommand = CreateParticipantCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await participantCommandService.Handle(createParticipantCommand, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromCreateParticipantResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdParticipant => CreatedAtAction(
                nameof(GetParticipantById),
                new { participantId = createdParticipant.Id.Value },
                ParticipantResourceFromEntityAssembler.ToResourceFromEntity(createdParticipant)));
    }

    [HttpDelete("{participantId:int}")]
    [EndpointSummary("Delete a participant")]
    [EndpointDescription("Remove a participant registration by its identifier")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteParticipant(
        [FromRoute] int participantId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteParticipantCommand(participantId);
        var result = await participantCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromDeleteParticipantResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory);
    }
}
