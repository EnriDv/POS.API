using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/pos/kds")]
[Authorize]
[ApiExplorerSettings(IgnoreApi = true)]
public class PosKdsController : ControllerBase
{
    private readonly ICommandService _commandService;

    public PosKdsController(ICommandService commandService) => _commandService = commandService;

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    [HttpGet("stations/{stationType}/items")]
    public async Task<IActionResult> GetStationItems([FromQuery] int locationId, string stationType)
    {
        // Mapear stationType a stationId (Cocina=1, Bar=2, etc.)
        var stationId = stationType.ToLower() switch
        {
            "cocina" => 1,
            "bar" => 2,
            _ => 0
        };

        if (stationId == 0)
            return BadRequest(new { error = "Invalid station type" });

        return Ok(await _commandService.GetActiveCommandsAsync(GetCompanyIdFromHeader(), stationId, locationId));
    }

    [HttpPatch("items/{itemId}/status")]
    public async Task<IActionResult> UpdateItemStatus([FromQuery] int commandId, int itemId, [FromBody] UpdateCommandItemStatusRequest request)
        => Ok(await _commandService.UpdateCommandItemStatusAsync(GetCompanyIdFromHeader(), commandId, itemId, request));
}
