using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/pos")]
[ApiExplorerSettings(IgnoreApi = true)]
public class PosSettingsController : ControllerBase
{
    private readonly IPosSettingsService _service;

    public PosSettingsController(IPosSettingsService service) => _service = service;

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    [HttpPut("settings/tax")]
    public async Task<IActionResult> UpdateTaxRate([FromBody] UpdateTaxSettingRequest request)
        => Ok(await _service.UpdateTaxRateAsync(GetCompanyIdFromHeader(), request));
}
