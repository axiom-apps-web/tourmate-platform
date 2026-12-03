using Microsoft.AspNetCore.Mvc;
using Tourmate.Platform.SafetyAndIncidentManagement.Application;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.CommandServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Application.Internal.QueryServices;
using Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/locations")]
public class LocationsController(LocationCommandService commandService, LocationQueryService queryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationResource>>> GetAllLocations([FromQuery] int? incidentId, [FromQuery] int? expeditionId, [FromQuery] int? touristId, CancellationToken cancellationToken)
    {
        var records = await queryService.HandleGetFilteredAsync(incidentId, expeditionId, touristId, cancellationToken);
        return Ok(records.Select(ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LocationResource>> GetLocationById(int id, CancellationToken cancellationToken)
    {
        var record = await queryService.HandleGetByIdAsync(id, cancellationToken);
        return record == null ? NotFound() : Ok(ToResource(record));
    }

    [HttpPost]
    public async Task<ActionResult<LocationResource>> CreateLocation([FromBody] SaveLocationResource resource, CancellationToken cancellationToken)
    {
        var expeditionId = resource.ExpeditionId ?? 0;
        var userId = resource.UserId ?? resource.TouristId;
        var touristId = userId ?? 0;
        if (expeditionId < 0 || touristId < 0) return BadRequest("Expedition ID and user/tourist ID must not be negative.");

        try
        {
            var record = await commandService.HandleCreateAsync(resource.IncidentId, expeditionId, touristId,
                resource.Latitude, resource.Longitude, resource.RecordedAt ?? resource.LastSyncAt ?? DateTimeOffset.UtcNow,
                resource.ExpectedLatitude ?? string.Empty, resource.ExpectedLongitude ?? string.Empty,
                resource.Alerts ?? string.Empty, resource.Telemetry ?? string.Empty, resource.Wearables ?? string.Empty,
                resource.DistanceFromRouteMeters, resource.HeartRate, resource.BloodOxygen, resource.Connectivity,
                resource.LastSyncAt, cancellationToken);
            return StatusCode(201, ToResource(record));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LocationResource>> UpdateLocation(int id, [FromBody] SaveLocationResource resource, CancellationToken cancellationToken)
    {
        if (id <= 0) return BadRequest("Location ID must be greater than zero.");
        var existing = await queryService.HandleGetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        var expeditionId = resource.ExpeditionId ?? existing.ExpeditionId;
        var userId = resource.UserId ?? resource.TouristId ?? existing.UserId ?? existing.TouristId;
        try
        {
            var record = await commandService.HandleUpdateAsync(id, resource.IncidentId, expeditionId, userId,
                resource.Latitude, resource.Longitude, resource.RecordedAt ?? resource.LastSyncAt ?? existing.RecordedAt,
                resource.ExpectedLatitude ?? string.Empty, resource.ExpectedLongitude ?? string.Empty,
                resource.Alerts ?? string.Empty, resource.Telemetry ?? string.Empty, resource.Wearables ?? string.Empty,
                resource.DistanceFromRouteMeters, resource.HeartRate, resource.BloodOxygen, resource.Connectivity,
                resource.LastSyncAt ?? existing.LastSyncAt, cancellationToken);
            return record == null ? NotFound() : Ok(ToResource(record));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteLocation(int id, CancellationToken cancellationToken)
    {
        var deleted = await commandService.HandleDeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private static LocationResource ToResource(Domain.Model.Aggregates.LocationRecord r)
    {
        var now = DateTimeOffset.UtcNow;
        var evaluated = SafetyAlertEvaluator.Evaluate(r.DistanceFromRouteMeters, r.HeartRate, r.BloodOxygen,
            r.Connectivity, r.LastSyncAt, now).Cast<object>().ToArray();
        return new LocationResource(r.Id, r.IncidentId, r.ExpeditionId, r.TouristId,
            r.Latitude, r.Longitude, r.RecordedAt, r.ExpectedLatitude, r.ExpectedLongitude,
            r.Alerts, r.Telemetry, r.Wearables, r.UserId ?? r.TouristId,
            r.DistanceFromRouteMeters, r.HeartRate, r.BloodOxygen, r.Connectivity, r.LastSyncAt, evaluated);
    }
}