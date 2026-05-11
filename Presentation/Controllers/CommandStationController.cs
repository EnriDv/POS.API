using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

/// <summary>
/// Endpoint INTERNO de administración. NO es parte del contrato público.
/// Configuración de estaciones KDS (Cocina, Bar, etc.).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class CommandStationController : ControllerBase
{
    private readonly IPosAdminService _adminService;
    public CommandStationController(IPosAdminService adminService) => _adminService = adminService;

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetStations(int companyId) => Ok(await _adminService.GetStationsAsync(companyId));

    [HttpPost("company/{companyId}")]
    public async Task<IActionResult> CreateStation(int companyId, [FromBody] CreateCommandStationRequest request) => Ok(await _adminService.CreateStationAsync(companyId, request));

    [HttpPut("company/{companyId}/{stationId}")]
    public async Task<IActionResult> UpdateStation(int companyId, int stationId, [FromBody] CreateCommandStationRequest request)
    {
        await _adminService.UpdateStationAsync(companyId, stationId, request);
        return NoContent();
    }

    [HttpDelete("company/{companyId}/{stationId}")]
    public async Task<IActionResult> DeleteStation(int companyId, int stationId)
    {
        await _adminService.DeleteStationAsync(companyId, stationId);
        return NoContent();
    }
}