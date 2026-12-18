using BookStore.Application.Inventory;
using BookStore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Api.Controllers;

[ApiController, Authorize(Roles = Roles.Admin), Route("api/admin/alerts")]
public sealed class InventoryAlertsController : ControllerBase
{
    private readonly IInventoryAlertService _alerts;
    public InventoryAlertsController(IInventoryAlertService alerts) => _alerts = alerts;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InventoryAlertDto>>> Open(CancellationToken ct)
        => Ok(await _alerts.GetOpenAsync(ct));

    [HttpPost("{id:guid}/acknowledge")]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken ct)
    {
        await _alerts.AcknowledgeAsync(id, ct);
        return NoContent();
    }
}
