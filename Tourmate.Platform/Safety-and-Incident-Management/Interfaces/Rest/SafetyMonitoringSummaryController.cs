using System.Text;
using Microsoft.AspNetCore.Mvc;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/safety-monitoring")]
public class SafetyMonitoringSummaryController(
    ILocationRepository locationRepository,
    ISafetyAlertRepository alertRepository,
    ITelemetryRepository telemetryRepository,
    IWearableRepository wearableRepository) : ControllerBase
{
    [HttpGet("summary/{expeditionId:int}")]
    public async Task<IActionResult> GetSummary(int expeditionId, CancellationToken cancellationToken)
    {
        if (expeditionId <= 0) return BadRequest("Expedition ID must be greater than zero.");
        var locations = await locationRepository.FindFilteredAsync(null, expeditionId, null, cancellationToken);
        var alerts = await alertRepository.FindFilteredAsync(expeditionId, null, cancellationToken);
        var telemetry = await telemetryRepository.FindByExpeditionIdAsync(expeditionId, cancellationToken);
        var wearables = await wearableRepository.FindByExpeditionIdAsync(expeditionId, cancellationToken);
        return Ok(new { expeditionId, locations, alerts, telemetry, wearables });
    }

    [HttpGet("export/{expeditionId:int}.csv")]
    public async Task<IActionResult> ExportCsv(int expeditionId, CancellationToken cancellationToken)
    {
        if (expeditionId <= 0) return BadRequest("Expedition ID must be greater than zero.");
        var locations = await locationRepository.FindFilteredAsync(null, expeditionId, null, cancellationToken);
        var alerts = await alertRepository.FindFilteredAsync(expeditionId, null, cancellationToken);

        var csv = new StringBuilder("recordType,id,expeditionId,userId,statusOrType,detailOrCoords\n");
        foreach (var loc in locations)
        {
            csv.Append("LOCATION,").Append(loc.Id).Append(',').Append(expeditionId).Append(',')
                .Append(loc.UserId ?? loc.TouristId).Append(',')
                .Append(EscapeCsv(loc.Connectivity ?? string.Empty)).Append(',')
                .Append(EscapeCsv($"{loc.Latitude},{loc.Longitude}")).Append('\n');
        }
        foreach (var alert in alerts)
        {
            csv.Append("ALERT,").Append(alert.Id).Append(',').Append(expeditionId).Append(',')
                .Append(alert.UserId?.ToString() ?? string.Empty).Append(',')
                .Append(alert.Type).Append(" (").Append(alert.Status).Append("),")
                .Append(EscapeCsv(alert.Message)).Append('\n');
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        Response.Headers.ContentDisposition = $"attachment; filename=expedition-{expeditionId}-safety.csv";
        return File(bytes, "text/csv; charset=utf-8");
    }

    private static string EscapeCsv(string value)
        => "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";
}

