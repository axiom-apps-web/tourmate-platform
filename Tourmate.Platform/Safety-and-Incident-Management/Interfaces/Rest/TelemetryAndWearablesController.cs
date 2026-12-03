using Microsoft.AspNetCore.Mvc;
using Tourmate.Platform.SafetyAndIncidentManagement.Application;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1")]
public class TelemetryAndWearablesController(
    ITelemetryRepository telemetryRepository,
    IWearableRepository wearableRepository,
    ISafetyAlertRepository alertRepository,
    IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet("telemetry")]
    public async Task<ActionResult<IEnumerable<TelemetryResource>>> GetTelemetry([FromQuery] int? expeditionId, CancellationToken cancellationToken)
    {
        if (expeditionId.HasValue && expeditionId.Value <= 0) return BadRequest("Expedition ID must be greater than zero.");
        var records = expeditionId.HasValue
            ? await telemetryRepository.FindByExpeditionIdAsync(expeditionId.Value, cancellationToken)
            : await telemetryRepository.ListAsync(cancellationToken);
        return Ok(records.Select(r => new TelemetryResource(r.Id, r.ExpeditionId, r.UserId, r.HeartRate, r.BloodOxygen,
            r.Connectivity, r.DistanceFromRouteMeters, r.RecordedAt)));
    }

    [HttpPost("telemetry")]
    public async Task<ActionResult<TelemetryResource>> CreateTelemetry([FromBody] CreateTelemetryResource resource, CancellationToken cancellationToken)
    {
        try
        {
            var record = new TelemetryRecord(resource.ExpeditionId, resource.UserId, resource.HeartRate, resource.BloodOxygen,
                resource.Connectivity, resource.DistanceFromRouteMeters, resource.RecordedAt);
            await telemetryRepository.AddAsync(record, cancellationToken);

            var triggered = SafetyAlertEvaluator.Evaluate(resource.DistanceFromRouteMeters, resource.HeartRate,
                resource.BloodOxygen, resource.Connectivity, record.RecordedAt, DateTimeOffset.UtcNow);
            foreach (var evaluated in triggered)
            {
                var alert = new SafetyAlert(resource.ExpeditionId, resource.UserId, null, evaluated.Type, evaluated.Message);
                await alertRepository.AddAsync(alert, cancellationToken);
            }
            await unitOfWork.CompleteAsync(cancellationToken);

            return StatusCode(201, new TelemetryResource(record.Id, record.ExpeditionId, record.UserId, record.HeartRate,
                record.BloodOxygen, record.Connectivity, record.DistanceFromRouteMeters, record.RecordedAt));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }

    [HttpGet("wearables")]
    public async Task<ActionResult<IEnumerable<WearableResource>>> GetWearables([FromQuery] int? expeditionId, CancellationToken cancellationToken)
    {
        if (expeditionId.HasValue && expeditionId.Value <= 0) return BadRequest("Expedition ID must be greater than zero.");
        var records = expeditionId.HasValue
            ? await wearableRepository.FindByExpeditionIdAsync(expeditionId.Value, cancellationToken)
            : await wearableRepository.ListAsync(cancellationToken);
        return Ok(records.Select(r => new WearableResource(r.Id, r.ExpeditionId, r.UserId, r.DeviceSerial,
            r.BatteryLevel, r.Status, r.LastSyncedAt)));
    }

    [HttpPost("wearables")]
    public async Task<ActionResult<WearableResource>> CreateWearable([FromBody] CreateWearableResource resource, CancellationToken cancellationToken)
    {
        try
        {
            var wearable = new WearableRecord(resource.ExpeditionId, resource.UserId, resource.DeviceSerial,
                resource.BatteryLevel, resource.Status, resource.LastSyncedAt);
            await wearableRepository.AddAsync(wearable, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return StatusCode(201, new WearableResource(wearable.Id, wearable.ExpeditionId, wearable.UserId,
                wearable.DeviceSerial, wearable.BatteryLevel, wearable.Status, wearable.LastSyncedAt));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }

    [HttpDelete("wearables/{id:int}")]
    public async Task<ActionResult> DeleteWearable(int id, CancellationToken cancellationToken)
    {
        var wearable = await wearableRepository.FindByIdAsync(id, cancellationToken);
        if (wearable == null) return NotFound();
        wearableRepository.Remove(wearable);
        await unitOfWork.CompleteAsync(cancellationToken);
        return NoContent();
    }
}

