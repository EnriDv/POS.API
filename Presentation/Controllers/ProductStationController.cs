using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

/// <summary>
/// Endpoint INTERNO de administración. NO es parte del contrato público.
/// Mapea productos a estaciones KDS (ej: Burger→Cocina, Beer→Bar).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class ProductStationController : ControllerBase
{
    private readonly IPosAdminService _adminService;
    public ProductStationController(IPosAdminService adminService) => _adminService = adminService;

    [HttpGet("company/{companyId}")]
    public async Task<IActionResult> GetProductStations(int companyId) => Ok(await _adminService.GetProductStationsAsync(companyId));

    [HttpPost("company/{companyId}")]
    public async Task<IActionResult> AssignProduct(int companyId, [FromBody] CreateProductStationRequest request) => Ok(await _adminService.AssignProductToStationAsync(companyId, request));

    [HttpDelete("company/{companyId}/{productStationId}")]
    public async Task<IActionResult> RemoveProduct(int companyId, int productStationId)
    {
        await _adminService.RemoveProductFromStationAsync(companyId, productStationId);
        return NoContent();
    }
}