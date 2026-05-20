using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/pos")]
[ApiExplorerSettings(IgnoreApi = true)]
public class PosAccountController : ControllerBase
{
    private readonly IPosAccountService _service;

    public PosAccountController(IPosAccountService service) => _service = service;

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    // ACCOUNTS
    [HttpGet("accounts")]
    public async Task<IActionResult> GetAccounts([FromQuery] int locationId)
        => Ok(await _service.GetAccountsAsync(GetCompanyIdFromHeader(), locationId));

    [HttpGet("accounts/{accountId}")]
    public async Task<IActionResult> GetAccount(int accountId)
        => Ok(await _service.GetAccountAsync(GetCompanyIdFromHeader(), accountId));

    [HttpPost("accounts")]
    public async Task<IActionResult> CreateAccount([FromQuery] int locationId, [FromBody] CreateAccountRequest request)
        => CreatedAtAction(nameof(GetAccount), await _service.CreateAccountAsync(GetCompanyIdFromHeader(), locationId, request));

    // WAITER ASSIGNMENT
    [HttpPatch("accounts/{accountId}/waiter")]
    public async Task<IActionResult> AssignWaiter(int accountId, [FromBody] AssignWaiterRequest request)
    {
        await _service.AssignWaiterAsync(GetCompanyIdFromHeader(), accountId, request);
        return NoContent();
    }

    // ITEMS
    [HttpPost("accounts/{accountId}/items")]
    public async Task<IActionResult> AddItem(int accountId, [FromBody] AddItemToAccountRequest request)
        => Ok(await _service.AddItemAsync(GetCompanyIdFromHeader(), accountId, request));

    // COMMANDS
    [HttpPost("accounts/{accountId}/commands")]
    public async Task<IActionResult> SendCommand(int accountId, [FromBody] SendCommandRequest request)
        => CreatedAtAction(nameof(GetAccount), await _service.SendCommandAsync(GetCompanyIdFromHeader(), accountId, request));

    [HttpPost("accounts/{accountId}/commands/{commandId}/reprint")]
    public async Task<IActionResult> ReprintCommand(int accountId, int commandId)
        => Ok(await _service.ReprintCommandAsync(GetCompanyIdFromHeader(), accountId, commandId));

    // PAYMENT
    [HttpPost("accounts/{accountId}/pay")]
    public async Task<IActionResult> PayAccount(int accountId, [FromBody] PayAccountRequest request)
        => Ok(await _service.PayAccountAsync(GetCompanyIdFromHeader(), accountId, request));

    // CANCEL
    [HttpPost("accounts/{accountId}/cancel")]
    public async Task<IActionResult> CancelAccount(int accountId, [FromBody] CancelAccountRequest request)
    {
        await _service.CancelAccountAsync(GetCompanyIdFromHeader(), accountId, request);
        return NoContent();
    }
}
