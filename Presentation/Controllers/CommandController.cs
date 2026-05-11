using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

/// <summary>
/// Endpoint INTERNO de administración. NO es parte del contrato público.
/// Usar preferentemente /api/v1/pos/kds del PosKdsController.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class CommandController : ControllerBase
{
    private readonly ICommandService _commandService;
    public CommandController(ICommandService commandService) => _commandService = commandService;

    [HttpGet("company/{companyId}/station/{stationId}/active")]
    public async Task<IActionResult> GetActiveCommands(int companyId, int stationId, [FromQuery] int? locationId = null) => 
        Ok(await _commandService.GetActiveCommandsAsync(companyId, stationId, locationId));

    [HttpGet("company/{companyId}/location/{locationId}/history")]
    public async Task<IActionResult> GetCommandHistory(int companyId, int locationId, [FromQuery] int take = 100) =>
        Ok(await _commandService.GetCommandHistoryAsync(companyId, locationId, take));

    [HttpPost("company/{companyId}/send")]
    public async Task<IActionResult> SendCommand(int companyId, [FromBody] SendCommandRequest request) => 
        Ok(await _commandService.SendCommandAsync(companyId, request));

    [HttpPatch("company/{companyId}/{commandId}/status")]
    public async Task<IActionResult> UpdateCommandStatus(int companyId, int commandId, [FromBody] UpdateCommandStatusRequest request) => 
        Ok(await _commandService.UpdateCommandStatusAsync(companyId, commandId, request));

    [HttpPatch("company/{companyId}/{commandId}/items/{itemId}/status")]
    public async Task<IActionResult> UpdateItemStatus(int companyId, int commandId, int itemId, [FromBody] UpdateCommandItemStatusRequest request) => 
        Ok(await _commandService.UpdateCommandItemStatusAsync(companyId, commandId, itemId, request));
}