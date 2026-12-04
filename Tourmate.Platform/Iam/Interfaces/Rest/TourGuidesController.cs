using System.Net.Mime;
using Tourmate.Platform.Iam.Application.CommandServices;
using Tourmate.Platform.Iam.Application.QueryServices;
using Tourmate.Platform.Iam.Domain.Model;
using Tourmate.Platform.Iam.Domain.Model.Commands;
using Tourmate.Platform.Iam.Domain.Model.Queries;
using Tourmate.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using Tourmate.Platform.Iam.Interfaces.Rest.Resources;
using Tourmate.Platform.Iam.Interfaces.Rest.Transform;
using Tourmate.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace Tourmate.Platform.Iam.Interfaces.Rest;

[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Tour guides")]
public class TourGuidesController(
    ITourGuideCommandService commandService,
    ITourGuideQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Create a tour guide profile")]
    [EndpointDescription("Creates a profile for an existing user with the Guide role.")]
    [ProducesResponseType(typeof(TourGuideResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTourGuideResource resource,
        CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(
            TourGuideCommandFromResourceAssembler.ToCreateCommand(resource),
            cancellationToken);

        if (result.IsFailure)
            return CreateErrorResult((TourGuideError)result.Error!, result.Message);

        var tourGuide = result.Value!;
        return CreatedAtAction(
            nameof(GetById),
            new { id = tourGuide.Id },
            TourGuideResourceFromEntityAssembler.ToResourceFromEntity(tourGuide));
    }

    [HttpGet("{id:int:min(1)}")]
    [EndpointSummary("Get a tour guide profile")]
    [EndpointDescription("Returns a tour guide profile by its identifier.")]
    [ProducesResponseType(typeof(TourGuideResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var tourGuide = await queryService.Handle(new GetTourGuideByIdQuery(id), cancellationToken);
        return tourGuide is null
            ? NotFound()
            : Ok(TourGuideResourceFromEntityAssembler.ToResourceFromEntity(tourGuide));
    }

    [HttpGet]
    [AllowAnonymous]
    [EndpointSummary("List tour guide profiles")]
    [EndpointDescription("Returns all tour guide profiles.")]
    [ProducesResponseType(typeof(IEnumerable<TourGuideResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var tourGuides = await queryService.Handle(new GetAllTourGuidesQuery(), cancellationToken);
        return Ok(tourGuides.Select(TourGuideResourceFromEntityAssembler.ToResourceFromEntity));
    }

    [HttpPut("{id:int:min(1)}")]
    [EndpointSummary("Update a tour guide profile")]
    [EndpointDescription("Updates the agency, languages, and phone number of a tour guide profile.")]
    [ProducesResponseType(typeof(TourGuideResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTourGuideResource resource,
        CancellationToken cancellationToken)
    {
        var tourGuide = await commandService.Handle(
            TourGuideCommandFromResourceAssembler.ToUpdateCommand(id, resource),
            cancellationToken);
        return tourGuide is null
            ? NotFound()
            : Ok(TourGuideResourceFromEntityAssembler.ToResourceFromEntity(tourGuide));
    }

    [HttpDelete("{id:int:min(1)}")]
    [EndpointSummary("Delete a tour guide profile")]
    [EndpointDescription("Deletes the tour guide profile without deleting its user account.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await commandService.Handle(new DeleteTourGuideCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private IActionResult CreateErrorResult(TourGuideError error, string message)
    {
        var statusCode = error switch
        {
            TourGuideError.UserNotFound => StatusCodes.Status404NotFound,
            TourGuideError.UserIsNotGuide => StatusCodes.Status400BadRequest,
            TourGuideError.UserAlreadyHasTourGuide => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
        return problemDetailsFactory.CreateProblemDetails(this, statusCode, error, message);
    }
}
