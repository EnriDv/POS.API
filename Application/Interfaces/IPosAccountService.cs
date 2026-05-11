using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;

namespace POS.API.Application.Interfaces;

public interface IPosAccountService
{
    // Accounts (Tickets in Sales terms)
    Task<List<AccountResponseDto>> GetAccountsAsync(int companyId, int locationId);
    Task<AccountResponseDto> GetAccountAsync(int companyId, int accountId);
    Task<AccountResponseDto> CreateAccountAsync(int companyId, int locationId, CreateAccountRequest request);
    Task<AccountResponseDto> AssignWaiterAsync(int companyId, int accountId, AssignWaiterRequest request);
    Task<AccountResponseDto> AddItemAsync(int companyId, int accountId, AddItemToAccountRequest request);
    Task<CommandResponseDto> SendCommandAsync(int companyId, int accountId, SendCommandRequest request);
    Task<AccountResponseDto> PayAccountAsync(int companyId, int accountId, PayAccountRequest request);
    Task CancelAccountAsync(int companyId, int accountId, CancelAccountRequest request);
    Task<CommandResponseDto> ReprintCommandAsync(int companyId, int accountId, int commandId);
}
