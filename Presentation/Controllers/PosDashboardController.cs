using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/pos/dashboard")]
[ApiExplorerSettings(IgnoreApi = true)]
public class PosDashboardController : ControllerBase
{
    private readonly IPosDashboardService _service;

    public PosDashboardController(IPosDashboardService service) => _service = service;

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    [HttpGet("sales/daily")]
    public async Task<IActionResult> GetDailySales([FromQuery] int locationId, [FromQuery] DateTime? date = null)
        => Ok(await _service.GetDailySalesAsync(GetCompanyIdFromHeader(), locationId, date));

    [HttpGet("products/top-sellers")]
    public async Task<IActionResult> GetTopSellers([FromQuery] int locationId, [FromQuery] int take = 10)
        => Ok(await _service.GetTopSellersAsync(GetCompanyIdFromHeader(), locationId, take));

    [HttpGet("products/low-stock")]
    public async Task<IActionResult> GetLowStock()
        => Ok(await _service.GetLowStockAsync(GetCompanyIdFromHeader()));

    [HttpGet("kds-status")]
    public async Task<IActionResult> GetKdsStatus([FromQuery] int locationId)
        => Ok(await _service.GetKdsStatusAsync(GetCompanyIdFromHeader(), locationId));
}
