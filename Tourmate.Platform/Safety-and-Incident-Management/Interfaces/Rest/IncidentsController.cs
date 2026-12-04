using Microsoft.AspNetCore.Mvc;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.CommandServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.QueryServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/incidents")]
public class IncidentsController : ControllerBase
{
    private readonly IncidentCommandService commandService;
    private readonly IncidentQueryService queryService;

    public IncidentsController(IIncidentRepository incidentRepository, IUnitOfWork unitOfWork)
    {
        commandService = new IncidentCommandService(incidentRepository, unitOfWork);
        queryService = new IncidentQueryService(incidentRepository);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<IncidentResource>>> GetAllIncidents(
        [FromQuery] int? activeTourId,
        [FromQuery] string? status,
        [FromQuery] string? severity,
        CancellationToken cancellationToken)
    {
        var incidents = await queryService.HandleGetFilteredAsync(activeTourId, status, severity, cancellationToken);
        var resources = incidents.Select(i => new IncidentResource(
            i.Id, i.Uuid, i.ActiveTourId, i.ReportedByUserId, i.Description,
            i.Latitude, i.Longitude, i.ReportedAt, i.Status, i.Severity,
            i.ResolutionNote, i.ReporterRole
        ));
        return Ok(resources);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncidentResource>> GetIncidentById(int id, CancellationToken cancellationToken)
    {
        var incident = await queryService.HandleGetByIdAsync(id, cancellationToken);
        if (incident == null) return NotFound();

        var resource = new IncidentResource(
            incident.Id, incident.Uuid, incident.ActiveTourId, incident.ReportedByUserId, incident.Description,
            incident.Latitude, incident.Longitude, incident.ReportedAt, incident.Status, incident.Severity,
            incident.ResolutionNote, incident.ReporterRole
        );
        return Ok(resource);
    }

    [HttpPost]
    public async Task<ActionResult<IncidentResource>> CreateIncident([FromBody] CreateIncidentResource resource, CancellationToken cancellationToken)
    {
        if (resource.ActiveTourId <= 0 || resource.ReportedByUserId <= 0)
            return BadRequest("Active tour ID and reported-by user ID must be greater than zero.");
        if (!TryParseReportedAt(resource.ReportedAt, out var reportedAt))
            return BadRequest("ReportedAt must be a valid ISO-8601 date or omitted.");

        var status = string.IsNullOrWhiteSpace(resource.Status) ? "OPEN" : resource.Status.Trim();
        var severity = string.IsNullOrWhiteSpace(resource.Severity) ? "MEDIUM" : resource.Severity.Trim();
        var resolutionNote = string.IsNullOrWhiteSpace(resource.ResolutionNote) ? string.Empty : resource.ResolutionNote.Trim();
        var reporterRole = string.IsNullOrWhiteSpace(resource.ReporterRole) ? "TOURIST" : resource.ReporterRole.Trim();
        var uuid = string.IsNullOrWhiteSpace(resource.Uuid) ? Guid.NewGuid().ToString() : resource.Uuid.Trim();
        var description = string.IsNullOrWhiteSpace(resource.Description) ? "Incident reported." : resource.Description.Trim();

        try
        {
            var incident = await commandService.HandleCreateAsync(
                uuid, resource.ActiveTourId, resource.ReportedByUserId, description,
                resource.Latitude, resource.Longitude, reportedAt, status,
                severity, resolutionNote, reporterRole, cancellationToken);

            var responseResource = new IncidentResource(
                incident.Id, incident.Uuid, incident.ActiveTourId, incident.ReportedByUserId, incident.Description,
                incident.Latitude, incident.Longitude, incident.ReportedAt, incident.Status, incident.Severity,
                incident.ResolutionNote, incident.ReporterRole);
            return CreatedAtAction(nameof(GetIncidentById), new { id = incident.Id }, responseResource);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<IncidentResource>> UpdateIncident(int id, [FromBody] UpdateIncidentResource resource, CancellationToken cancellationToken)
    {
        var existingIncident = await queryService.HandleGetByIdAsync(id, cancellationToken);
        if (existingIncident == null) return NotFound();

        var status = string.IsNullOrWhiteSpace(resource.Status) ? existingIncident.Status : resource.Status.Trim();
        var severity = string.IsNullOrWhiteSpace(resource.Severity) ? existingIncident.Severity : resource.Severity.Trim();
        var resolutionNote = string.IsNullOrWhiteSpace(resource.ResolutionNote) ? existingIncident.ResolutionNote : resource.ResolutionNote.Trim();
        var reporterRole = string.IsNullOrWhiteSpace(resource.ReporterRole) ? existingIncident.ReporterRole : resource.ReporterRole.Trim();
        var description = string.IsNullOrWhiteSpace(resource.Description) ? existingIncident.Description : resource.Description.Trim();
        var reportedAt = existingIncident.ReportedAt;
        if (!string.IsNullOrWhiteSpace(resource.ReportedAt)
            && !TryParseReportedAt(resource.ReportedAt, out reportedAt))
            return BadRequest("ReportedAt must be a valid ISO-8601 date.");

        var activeTourId = resource.ActiveTourId > 0 ? resource.ActiveTourId : existingIncident.ActiveTourId;
        var reportedByUserId = resource.ReportedByUserId > 0 ? resource.ReportedByUserId : existingIncident.ReportedByUserId;

        try
        {
            var incident = await commandService.HandleUpdateAsync(
                id, activeTourId, reportedByUserId, description, resource.Latitude, resource.Longitude,
                status, severity, resolutionNote, reporterRole, reportedAt, cancellationToken);
            if (incident == null) return NotFound();

            var responseResource = new IncidentResource(
                incident.Id, incident.Uuid, incident.ActiveTourId, incident.ReportedByUserId, incident.Description,
                incident.Latitude, incident.Longitude, incident.ReportedAt, incident.Status, incident.Severity,
                incident.ResolutionNote, incident.ReporterRole);
            return Ok(responseResource);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteIncident(int id, CancellationToken cancellationToken)
    {
        var deleted = await commandService.HandleDeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound();

        return NoContent();
    }

    [HttpGet("by-active-tour/{activeTourId:int}")]
    public async Task<ActionResult<IEnumerable<IncidentResource>>> GetIncidentsByActiveTour(int activeTourId, CancellationToken cancellationToken)
    {
        if (activeTourId <= 0) return BadRequest("Active tour ID must be greater than zero.");
        var incidents = await queryService.HandleGetByActiveTourIdAsync(activeTourId, cancellationToken);
        var resources = incidents.Select(i => new IncidentResource(i.Id, i.Uuid, i.ActiveTourId, i.ReportedByUserId,
            i.Description, i.Latitude, i.Longitude, i.ReportedAt, i.Status, i.Severity, i.ResolutionNote, i.ReporterRole));
        return Ok(resources);
    }

    [HttpGet("by-uuid/{uuid}")]
    public async Task<ActionResult<IncidentResource>> GetIncidentByUuid(string uuid, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(uuid)) return BadRequest("UUID is required.");
        var incident = await queryService.HandleGetByUuidAsync(uuid.Trim(), cancellationToken);
        if (incident == null) return NotFound();
        return Ok(new IncidentResource(incident.Id, incident.Uuid, incident.ActiveTourId, incident.ReportedByUserId,
            incident.Description, incident.Latitude, incident.Longitude, incident.ReportedAt, incident.Status,
            incident.Severity, incident.ResolutionNote, incident.ReporterRole));
    }

    private static DateTimeOffset ParseReportedAt(string? reportedAtValue)
    {
        if (string.IsNullOrWhiteSpace(reportedAtValue))
        {
            return DateTimeOffset.UtcNow;
        }

        return DateTimeOffset.TryParse(reportedAtValue, out var parsed)
            ? parsed
            : DateTimeOffset.UtcNow;
    }

    private static bool TryParseReportedAt(string? reportedAtValue, out DateTimeOffset reportedAt)
    {
        if (string.IsNullOrWhiteSpace(reportedAtValue))
        {
            reportedAt = DateTimeOffset.UtcNow;
            return true;
        }

        if (DateTimeOffset.TryParse(reportedAtValue, out var parsed))
        {
            reportedAt = parsed;
            return true;
        }

        reportedAt = default;
        return false;
    }
}