using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;

namespace POS.API.Application.Interfaces;

public interface IPosAdminService
{
    // Estaciones
    Task<List<CommandStationResponseDto>> GetStationsAsync(int companyId);
    Task<CommandStationResponseDto> CreateStationAsync(int companyId, CreateCommandStationRequest request);
    Task UpdateStationAsync(int companyId, int stationId, CreateCommandStationRequest request);
    Task DeleteStationAsync(int companyId, int stationId);

    // Ruteo de Productos a Estaciones
    Task<List<ProductStationResponseDto>> GetProductStationsAsync(int companyId);
    Task<ProductStationResponseDto> AssignProductToStationAsync(int companyId, CreateProductStationRequest request);
    Task RemoveProductFromStationAsync(int companyId, int productStationId);
}

public interface ICommandService
{
    Task<CommandResponseDto> SendCommandAsync(int companyId, SendCommandRequest request);
    Task<List<CommandResponseDto>> GetActiveCommandsAsync(int companyId, int stationId, int? locationId = null);
    Task<List<CommandResponseDto>> GetCommandHistoryAsync(int companyId, int locationId, int take = 100);
    Task<CommandResponseDto> UpdateCommandStatusAsync(int companyId, int commandId, UpdateCommandStatusRequest request);
    Task<CommandResponseDto> UpdateCommandItemStatusAsync(int companyId, int commandId, int itemId, UpdateCommandItemStatusRequest request);
}