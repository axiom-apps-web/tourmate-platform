using Microsoft.AspNetCore.Mvc;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Model.Aggregates;
using Tourmate.Platform.SafetyAndIncidentManagement.Domain.Repositories;
using Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest.Resources;
using Tourmate.Platform.Shared.Domain.Repositories;

namespace Tourmate.Platform.SafetyAndIncidentManagement.Interfaces.Rest;

[ApiController]
[Route("api/v1/alerts")]
public class SafetyAlertsController(ISafetyAlertRepository repository, IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlertResource>>> GetAlerts([FromQuery] int? expeditionId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var alerts = await repository.FindFilteredAsync(expeditionId, status, cancellationToken);
        return Ok(alerts.Select(ToResource));
    }

    [HttpPost]
    public async Task<ActionResult<AlertResource>> CreateAlert([FromBody] CreateAlertResource resource, CancellationToken cancellationToken)
    {
        try
        {
            var alert = new SafetyAlert(resource.ExpeditionId, resource.UserId, resource.IncidentId, resource.Type, resource.Message);
            await repository.AddAsync(alert, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return StatusCode(201, ToResource(alert));
        }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }
    }

    [HttpPatch("{id:int}/acknowledge")]
    public async Task<ActionResult<AlertResource>> AcknowledgeAlert(int id, CancellationToken cancellationToken)
    {
        var alert = await repository.FindByIdAsync(id, cancellationToken);
        if (alert == null) return NotFound();
        try
        {
            alert.Acknowledge();
            repository.Update(alert);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Ok(ToResource(alert));
        }
        catch (InvalidOperationException exception) { return Conflict(exception.Message); }
    }

    [HttpPatch("{id:int}/resolve")]
    public async Task<ActionResult<AlertResource>> ResolveAlert(int id, CancellationToken cancellationToken)
    {
        var alert = await repository.FindByIdAsync(id, cancellationToken);
        if (alert == null) return NotFound();
        alert.Resolve();
        repository.Update(alert);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Ok(ToResource(alert));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAlert(int id, CancellationToken cancellationToken)
    {
        var alert = await repository.FindByIdAsync(id, cancellationToken);
        if (alert == null) return NotFound();
        repository.Remove(alert);
        await unitOfWork.CompleteAsync(cancellationToken);
        return NoContent();
    }

    private static AlertResource ToResource(SafetyAlert alert)
        => new(alert.Id, alert.ExpeditionId, alert.UserId, alert.IncidentId, alert.Type, alert.Status, alert.Message, alert.AcknowledgedAt, alert.ResolvedAt);
}

