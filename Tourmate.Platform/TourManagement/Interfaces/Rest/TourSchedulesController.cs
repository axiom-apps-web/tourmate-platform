using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Tourmate.Platform.Resources.Errors;
using Tourmate.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Tourmate.Platform.TourManagement.Application.CommandServices;
using Tourmate.Platform.TourManagement.Application.QueryService;
using Tourmate.Platform.TourManagement.Domain.Model.Aggregates;
using Tourmate.Platform.TourManagement.Domain.Model.Commands;
using Tourmate.Platform.TourManagement.Domain.Model.Queries;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;
using Tourmate.Platform.TourManagement.Interfaces.Rest.Transform;

namespace Tourmate.Platform.TourManagement.Interfaces.Rest;


[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Available Tour schedule endpoints")]
public class TourSchedulesController(
    ITourScheduleCommandService tourScheduleCommandService,
    ITourScheduleQueryService tourScheduleQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory
    ) : ControllerBase
{
    
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;
    
    [HttpGet("{tourScheduleId:int}")]
    [EndpointSummary("Get a Tour schedule by Id")]
    [EndpointDescription("Get a Tour schedule by Id its unique identifier")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTourScheduleById(int tourScheduleId, CancellationToken cancellationToken)
    {
        var getTourScheduleByIdQuery = new GetTourScheduleByIdQuery(tourScheduleId);
        var tourSchedule = await tourScheduleQueryService.Handle(getTourScheduleByIdQuery, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromGetTourScheduleByIdResult(
            this,
            tourSchedule,
            _errorLocalizer,
            _problemDetailsFactory,
            foundTourSchedule => Ok(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(foundTourSchedule)));
    }
    
    [HttpGet]
    [EndpointSummary("Get all Tour schedules")]
    [EndpointDescription("Get all Tour schedules")]
    [ProducesResponseType(typeof(List<TourScheduleResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTourSchedules(CancellationToken cancellationToken)
    {
        var getAllTourSchedulesQuery = new GetAllTourSchedulesQuery();
        var tours = await tourScheduleQueryService.Handle(getAllTourSchedulesQuery, cancellationToken);
        var tourResources = tours.Select(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(tourResources);
    }
    
    [HttpPost]
    [EndpointSummary("Create Tour Schedule")]
    [EndpointDescription("Create a new Tour Schedule")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTourSchedule(CreateTourScheduleResource resource, CancellationToken cancellationToken)
    {
        var command = CreateTourScheduleCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            createdTourSchedule => CreatedAtAction(nameof(GetTourScheduleById), new { tourScheduleId = createdTourSchedule.Id },
                TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(createdTourSchedule)));
    }
    
    [HttpPost("{tourScheduleId:int}/open")]
    [EndpointSummary("Open Tour Schedule")]
    [EndpointDescription("Open a Tour Schedule")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> OpenTourSchedule(int tourScheduleId, CancellationToken cancellationToken)
    {
        var command = new OpenTourScheduleCommand(tourScheduleId);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            tourSchedule => Ok(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(tourSchedule)));
    }
    
    [HttpPut("{tourScheduleId:int}")]
    [EndpointSummary("Update a tour schedule")]
    [EndpointDescription("Update a tour schedule")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTourSchedule(int tourScheduleId,
        UpdateTourScheduleResource resource,
        CancellationToken cancellationToken)
    {
        var command = UpdateTourScheduleCommandFromResourceAssembler.ToCommandFromResource(tourScheduleId, resource);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            createdTourSchedule => CreatedAtAction(nameof(GetTourScheduleById), new { tourScheduleId = createdTourSchedule.Id },
                TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(createdTourSchedule)));
    }
    
    [HttpDelete("{tourScheduleId:int}")]
    [EndpointSummary("Delete a Tour Schedule")]
    [EndpointDescription("Delete a Tour Schedule")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTourSchedule(int tourScheduleId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteTourScheduleCommand(tourScheduleId);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromDeleteTourScheduleResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory);
    }
    
    [HttpPost("{tourScheduleId:int}/close")]
    [EndpointSummary("Close Tour Schedule")]
    [EndpointDescription("Close a Tour Schedule")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CloseTourSchedule(int tourScheduleId, CancellationToken cancellationToken)
    {
        var command = new CloseTourScheduleCommand(tourScheduleId);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            tourSchedule => Ok(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(tourSchedule)));
    }
    
    [HttpPost("{tourScheduleId:int}/participants")]
    [EndpointSummary("Add a Participant")]
    [EndpointDescription("Add a new Participant")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddParticipant(int tourScheduleId, AddParticipantResource resource, CancellationToken cancellationToken)
    {
        var command = AddParticipantCommandFromResourceAssembler.ToCommandFromResource(tourScheduleId, resource);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            tourSchedule => Ok(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(tourSchedule)));
    }
    
    [HttpDelete("{tourScheduleId:int}/participants/{participantId:int}")]
    [EndpointSummary("Remove a Participant")]
    [EndpointDescription("Remove a Participant")]
    [ProducesResponseType(typeof(TourScheduleResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RemoveParticipant(int tourScheduleId, int participantId, CancellationToken cancellationToken)
    {
        var command = new RemoveParticipantCommand(tourScheduleId, participantId);
        var result = await tourScheduleCommandService.Handle(command, cancellationToken);

        return TourManagementActionsResultAssembler.ToActionResultFromResult<TourSchedule>(
            this,
            result,
            _problemDetailsFactory,
            tourSchedule => Ok(TourScheduleResourceFromEntityAssembler.ToResourceFromEntity(tourSchedule)));
    }
}